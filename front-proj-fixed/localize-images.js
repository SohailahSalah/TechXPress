#!/usr/bin/env node
/*
 * localize-images.js
 * -------------------
 * بينزّل كل الصور اللي الصفحات بتحمّلها من Unsplash و Wikimedia
 * وبيحطها في  assets/images/  وبعدين بيغيّر الـ src في ملفات الـ HTML
 * لمسار محلي (assets/images/...).
 *
 * التشغيل (من نفس فولدر المشروع):
 *     node localize-images.js
 *
 * المطلوب: Node 18 أو أحدث، وإنترنت وقت التشغيل بس (مرة واحدة).
 *
 * - لو صورة فشل تنزيلها، الـ src بتاعها بيفضل زي ما هو (مش هتبوّظ الصفحة).
 * - لو الصورة موجودة بالفعل في assets/images/ مش بينزّلها تاني (تقدر تحط صورك بإيدك بنفس الاسم).
 * - تقدر تشغّله أكتر من مرة، مفيش مشكلة.
 */

const fs = require('fs');
const path = require('path');

if (typeof fetch !== 'function') {
  console.error('محتاج Node 18 أو أحدث (الحالي: ' + process.version + ')');
  process.exit(1);
}

const ROOT = __dirname;
const OUT_DIR = path.join(ROOT, 'assets', 'images');
const UA = 'front-proj-image-localizer/1.0 (local dev script)';

// أسماء واضحة للصور حسب استخدامها في الصفحات
const NAMES = {
  'photo-1496181133206-80ce9b88a853': 'laptop-1.jpg',
  'photo-1517336714731-489689fd1ca8': 'laptop-2.jpg',
  'photo-1611186871348-b1ce696e52c9': 'laptop-3.jpg',
  'photo-1593642632823-8f785ba67e45': 'laptop-4.jpg',
  'photo-1606220588913-b3aacb4d2f46': 'earbuds.jpg',
  'photo-1505740420928-5e560c06d30e': 'headphones.jpg',
  'photo-1516035069371-29a1b244cc32': 'camera.jpg',
};

const UNSPLASH_RE = /https:\/\/images\.unsplash\.com\/(photo-[\w-]+)\?[^"'\s)]*/g;
const VISA_RE = /https:\/\/upload\.wikimedia\.org\/[^"'\s)]*Visa_Inc\._logo\.svg[^"'\s)]*/g;
const VISA_SOURCE = 'https://upload.wikimedia.org/wikipedia/commons/5/5e/Visa_Inc._logo.svg';

const htmlFiles = fs.readdirSync(ROOT).filter((f) => f.toLowerCase().endsWith('.html'));
const pages = Object.fromEntries(
  htmlFiles.map((f) => [f, fs.readFileSync(path.join(ROOT, f), 'utf8')])
);

// 1) اجمع كل الصور المستخدمة، وخد أكبر عرض مستخدم لكل صورة
const jobs = new Map(); // key -> { file, url }
for (const html of Object.values(pages)) {
  for (const m of html.matchAll(UNSPLASH_RE)) {
    const key = m[1];
    const w = Number((m[0].match(/[?&]w=(\d+)/) || [])[1]) || 0;
    const job = jobs.get(key) || { file: NAMES[key] || key + '.jpg', width: 0 };
    job.width = Math.max(job.width, w);
    jobs.set(key, job);
  }
  if (VISA_RE.test(html)) jobs.set('visa', { file: 'visa.svg', url: VISA_SOURCE });
  VISA_RE.lastIndex = 0;
}
for (const [key, job] of jobs) {
  if (key !== 'visa') {
    job.url = `https://images.unsplash.com/${key}?q=80&w=${job.width || 800}&auto=format&fit=crop`;
  }
}

if (jobs.size === 0) {
  console.log('مفيش لينكات صور خارجية في ملفات الـ HTML. (يمكن اتحوّلت قبل كده.)');
  process.exit(0);
}

async function download(url, dest) {
  const res = await fetch(url, { headers: { 'User-Agent': UA } });
  if (!res.ok) throw new Error('HTTP ' + res.status);
  const type = res.headers.get('content-type') || '';
  if (!type.startsWith('image/')) throw new Error('مش صورة (content-type: ' + type + ')');
  fs.writeFileSync(dest, Buffer.from(await res.arrayBuffer()));
}

(async () => {
  fs.mkdirSync(OUT_DIR, { recursive: true });
  const ok = new Set();
  let failed = 0;

  for (const [key, job] of jobs) {
    const dest = path.join(OUT_DIR, job.file);
    try {
      if (fs.existsSync(dest) && fs.statSync(dest).size > 0) {
        console.log('  موجودة   ' + job.file);
      } else {
        await download(job.url, dest);
        console.log('  اتنزّلت  ' + job.file);
      }
      ok.add(key);
    } catch (err) {
      failed++;
      console.log('  فشلت     ' + job.file + '  (' + err.message + ')');
      console.log('           ' + job.url);
    }
  }

  // 2) غيّر الـ src في الـ HTML للصور اللي نزلت بنجاح بس
  let changedFiles = 0;
  for (const [file, html] of Object.entries(pages)) {
    let out = html;
    out = out.replace(UNSPLASH_RE, (full, key) =>
      ok.has(key) ? 'assets/images/' + jobs.get(key).file : full
    );
    if (ok.has('visa')) out = out.replace(VISA_RE, 'assets/images/' + jobs.get('visa').file);
    if (out !== html) {
      fs.writeFileSync(path.join(ROOT, file), out, 'utf8');
      changedFiles++;
    }
  }

  console.log('\nخلص: ' + ok.size + ' صورة جاهزة، ' + failed + ' فشلت، ' + changedFiles + ' ملف HTML اتعدّل.');
  if (failed) {
    console.log('الصور اللي فشلت لسه على لينكاتها الأصلية. نزّلها بإيدك من اللينك المكتوب فوق وحطها في assets/images/ بنفس الاسم، وشغّل السكريبت تاني.');
    process.exit(2);
  }
})();
