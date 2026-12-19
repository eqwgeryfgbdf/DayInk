/* DayInk 時景 — 推廣網站動態
   每個動畫都在示範產品本身：節氣換景、天氣圖層、播放模式。
   全頁共用一個 requestAnimationFrame 迴圈；畫面外的畫布不更新。 */
(() => {
'use strict';

const reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;
const hover = matchMedia('(hover: hover) and (pointer: fine)').matches;
const $ = (s, r = document) => r.querySelector(s);
const $$ = (s, r = document) => [...r.querySelectorAll(s)];
const clamp = (v, a, b) => Math.min(b, Math.max(a, v));
const R = (a, b) => a + Math.random() * (b - a);
const TAU = Math.PI * 2;

const TERMS = '小寒 大寒 立春 雨水 驚蟄 春分 清明 穀雨 立夏 小滿 芒種 夏至 小暑 大暑 立秋 處暑 白露 秋分 寒露 霜降 立冬 小雪 大雪 冬至'.split(' ');

// 畫作資料。effect 與 App 內 src/Design.cs 的天氣特效一致。
const ART = {
  term03: { name: '立春', effect: ['pink'], desc: '燕子掠過簷角，桃枝先醒。' },
  term04: { name: '雨水', effect: ['rain'], desc: '細雨落進湖心，紙傘靜靜停在石階。' },
  term07: { name: '清明', effect: ['fog'], desc: '柳絲垂到水面，小舟繫在岸邊。' },
  term09: { name: '立夏', effect: ['firefly'], desc: '荷花初開，蜻蜓停在花苞上。' },
  term12: { name: '夏至', effect: ['shimmer'], desc: '白晝最長的一天，海面閃著碎光。', dark: true },
  term14: { name: '大暑', effect: ['shimmer'], desc: '竹簾半捲，一盤西瓜對著海。' },
  term15: { name: '立秋', effect: ['leaves'], desc: '楓葉先紅了幾片，石燈旁蕨葉猶青。' },
  term18: { name: '秋分', effect: ['leaves'], desc: '晝夜平分，夕陽沉進湖灣。' },
  term20: { name: '霜降', effect: ['snow'], desc: '柿子掛滿枝頭，白霜落上牆瓦。' },
  term23: { name: '大雪', effect: ['snow'], desc: '雪夜裡的山屋，窗內留著一盞燈。', dark: true },
  term24: { name: '冬至', effect: ['steam'], desc: '一碗湯圓，熱氣在燈下升起。', dark: true },
  term01: { name: '小寒', effect: ['snow'], desc: '紅梅覆雪，小鳥停在枝頭。' },
};
const SEASONS = [
  { name: '春', tint: '#f3e9e3', accent: '#c4606e' },
  { name: '夏', tint: '#e3eee8', accent: '#2f7f74' },
  { name: '秋', tint: '#f4e6d6', accent: '#c0532b' },
  { name: '冬', tint: '#e6ebf1', accent: '#3a5a86' },
];
const STEPS = ['term03', 'term04', 'term07', 'term09', 'term12', 'term14', 'term15', 'term18', 'term20', 'term23', 'term24', 'term01'];
const src = key => `images/${key}.webp`;
const srcset = key => `images/${key}-640.webp 640w, images/${key}.webp 1600w`;

/* ============ 共用動畫迴圈 ============ */
const tickers = new Set();
let raf = 0;
function loop(now) {
  for (const fn of tickers) fn(now);
  raf = tickers.size ? requestAnimationFrame(loop) : 0;
}
const addTicker = fn => { tickers.add(fn); if (!raf) raf = requestAnimationFrame(loop); };
const removeTicker = fn => tickers.delete(fn);

/* ============ 天氣圖層 ============ */
const EFFECTS = {
  rain: {
    count: 170,
    spawn(w, h, init) {
      if (Math.random() < 0.14) return { k: 1, x: R(0, w), y: R(h * 0.66, h * 0.98), r: init ? R(0, 20) : 0, max: R(10, 26) };
      return { k: 0, x: R(-0.05, 1.15) * w, y: init ? R(0, h) : R(-h * 0.25, 0), len: R(12, 26), v: R(620, 900), a: R(0.18, 0.5) };
    },
    update(q, dt, w, h) {
      if (q.k) { q.r += 22 * dt; return q.r < q.max; }
      q.y += q.v * dt; q.x -= q.v * 0.17 * dt;
      return q.y < h + 30;
    },
    draw(x, q) {
      if (q.k) {
        x.strokeStyle = `rgba(255,255,255,${0.6 * (1 - q.r / q.max)})`;
        x.lineWidth = 1;
        x.beginPath(); x.ellipse(q.x, q.y, q.r, q.r * 0.28, 0, 0, TAU); x.stroke();
        return;
      }
      // 淺色底圖上也看得見：先畫一道淡淡的暗邊，再畫亮雨絲
      x.lineWidth = 1.2;
      x.strokeStyle = `rgba(40,62,70,${q.a * 0.35})`;
      x.beginPath(); x.moveTo(q.x + 1, q.y); x.lineTo(q.x + 1 + q.len * 0.17, q.y - q.len); x.stroke();
      x.strokeStyle = `rgba(255,255,255,${q.a + 0.15})`;
      x.beginPath(); x.moveTo(q.x, q.y); x.lineTo(q.x + q.len * 0.17, q.y - q.len); x.stroke();
    },
  },
  snow: {
    count: 150,
    spawn(w, h, init) {
      const r = R(0.7, 2.9);
      return { x: R(0, w), y: init ? R(0, h) : R(-20, -4), r, v: 14 + r * R(9, 16), ph: R(0, TAU), sw: R(10, 28), sp: R(0.6, 1.6) };
    },
    update(q, dt, w, h) {
      q.y += q.v * dt; q.ph += q.sp * dt; q.x += Math.sin(q.ph) * q.sw * dt;
      return q.y < h + 6;
    },
    draw(x, q) {
      x.fillStyle = `rgba(255,255,255,${0.45 + q.r * 0.17})`;
      x.beginPath(); x.arc(q.x, q.y, q.r, 0, TAU); x.fill();
    },
  },
  pink: {
    count: 42,
    spawn(w, h, init) {
      return { x: init ? R(0, w) : R(-0.2, 0.9) * w, y: init ? R(0, h) : R(-30, -8), s: R(3, 6.5), v: R(24, 52), vx: R(14, 44), rot: R(0, TAU), vr: R(-2, 2), ph: R(0, TAU), hue: R(340, 356) };
    },
    update(q, dt, w, h) {
      q.y += q.v * dt; q.x += (q.vx + Math.sin(q.ph) * 24) * dt; q.ph += dt * 1.4; q.rot += q.vr * dt;
      return q.y < h + 12 && q.x < w + 20;
    },
    draw(x, q) {
      x.save(); x.translate(q.x, q.y); x.rotate(q.rot); x.scale(1, Math.abs(Math.cos(q.ph)) * 0.7 + 0.3);
      x.fillStyle = `hsla(${q.hue},72%,86%,.9)`;
      x.beginPath(); x.ellipse(0, 0, q.s, q.s * 0.62, 0, 0, TAU); x.fill();
      x.restore();
    },
  },
  leaves: {
    count: 26,
    colors: ['#c84a26', '#e07a2e', '#b33a1f', '#e3a03a', '#9e3a24'],
    spawn(w, h, init) {
      return { x: init ? R(0, w) : R(0.1, 1.1) * w, y: init ? R(0, h) : R(-40, -10), s: R(5, 9.5), v: R(30, 60), vx: R(-34, -8), rot: R(0, TAU), vr: R(-2.4, 2.4), ph: R(0, TAU), c: this.colors[Math.floor(R(0, 5))] };
    },
    update(q, dt, w, h) {
      q.y += q.v * dt; q.x += (q.vx + Math.sin(q.ph) * 30) * dt; q.ph += dt * 1.8; q.rot += q.vr * dt;
      return q.y < h + 16 && q.x > -20;
    },
    draw(x, q) {
      x.save(); x.translate(q.x, q.y); x.rotate(q.rot); x.scale(1, Math.cos(q.ph) * 0.6 + 0.4);
      x.fillStyle = q.c; x.globalAlpha = 0.9;
      x.beginPath(); x.moveTo(-q.s, 0);
      x.quadraticCurveTo(0, -q.s * 0.75, q.s, 0); x.quadraticCurveTo(0, q.s * 0.75, -q.s, 0); x.fill();
      x.restore();
    },
  },
  fog: {
    count: 7, min: 4,
    spawn(w, h, init) {
      const r = R(0.22, 0.45) * w;
      return { x: init ? R(-r, w) : -r, y: R(0.3, 0.92) * h, r, v: R(6, 16), a: R(0.07, 0.15) };
    },
    update(q, dt, w) { q.x += q.v * dt; return q.x - q.r < w; },
    draw(x, q) {
      const g = x.createRadialGradient(q.x, q.y, 0, q.x, q.y, q.r);
      g.addColorStop(0, `rgba(255,255,255,${q.a})`); g.addColorStop(1, 'rgba(255,255,255,0)');
      x.fillStyle = g; x.beginPath(); x.ellipse(q.x, q.y, q.r, q.r * 0.42, 0, 0, TAU); x.fill();
    },
  },
  firefly: {
    count: 34,
    spawn(w, h) { return { x: R(0, w), y: R(0.3, 0.98) * h, vx: R(-12, 12), vy: R(-8, 8), ph: R(0, TAU), sp: R(1.2, 2.6) }; },
    update(q, dt, w, h) {
      q.vx = clamp(q.vx + R(-40, 40) * dt, -18, 18); q.vy = clamp(q.vy + R(-40, 40) * dt, -14, 14);
      q.x += q.vx * dt; q.y += q.vy * dt; q.ph += q.sp * dt;
      return q.x > -10 && q.x < w + 10 && q.y > h * 0.2 && q.y < h + 10;
    },
    draw(x, q) {
      const a = (Math.sin(q.ph) + 1) / 2;
      const g = x.createRadialGradient(q.x, q.y, 0, q.x, q.y, 9);
      g.addColorStop(0, `rgba(255,245,170,${0.95 * a})`); g.addColorStop(0.3, `rgba(255,226,120,${0.4 * a})`); g.addColorStop(1, 'rgba(255,220,120,0)');
      x.fillStyle = g; x.beginPath(); x.arc(q.x, q.y, 9, 0, TAU); x.fill();
    },
  },
  shimmer: {
    count: 55,
    spawn(w, h) { return { x: R(0, w), y: R(0.55, 0.97) * h, ph: R(0, TAU), sp: R(1.4, 3.4), s: R(2, 6) }; },
    update(q, dt) { q.ph += q.sp * dt; return true; },
    draw(x, q) {
      const a = Math.pow(Math.max(0, Math.sin(q.ph)), 3);
      if (a < 0.02) return;
      x.strokeStyle = `rgba(255,252,230,${a})`; x.lineWidth = 1;
      x.beginPath(); x.moveTo(q.x - q.s, q.y); x.lineTo(q.x + q.s, q.y); x.moveTo(q.x, q.y - q.s * 0.6); x.lineTo(q.x, q.y + q.s * 0.6); x.stroke();
    },
  },
  steam: {
    count: 24, min: 10,
    spawn(w, h, init) {
      const max = R(2.6, 4.6);
      return { x: w * R(0.53, 0.63), y: h * 0.5, r: R(w * 0.012, w * 0.024), v: R(h * 0.03, h * 0.06), life: init ? R(0, max) : 0, max, ph: R(0, TAU) };
    },
    update(q, dt, w) {
      q.life += dt; q.y -= q.v * dt; q.x += Math.sin(q.life * 1.6 + q.ph) * w * 0.008 * dt; q.r += w * 0.006 * dt;
      return q.life < q.max;
    },
    draw(x, q) {
      const t = q.life / q.max, a = 0.2 * Math.min(1, t * 4) * (1 - t);
      const g = x.createRadialGradient(q.x, q.y, 0, q.x, q.y, q.r);
      g.addColorStop(0, `rgba(255,248,235,${a})`); g.addColorStop(1, 'rgba(255,248,235,0)');
      x.fillStyle = g; x.beginPath(); x.arc(q.x, q.y, q.r, 0, TAU); x.fill();
    },
  },
  embers: {
    count: 46,
    spawn(w, h, init) { return { x: R(0, w), y: init ? R(0, h) : h + 8, v: R(18, 52), s: R(1, 2.6), ph: R(0, TAU) }; },
    update(q, dt) { q.y -= q.v * dt; q.ph += dt * 2.2; q.x += Math.sin(q.ph) * 10 * dt; return q.y > -10; },
    draw(x, q) {
      const a = 0.5 + Math.sin(q.ph * 2.3) * 0.3;
      const g = x.createRadialGradient(q.x, q.y, 0, q.x, q.y, q.s * 4);
      g.addColorStop(0, `rgba(255,214,140,${a})`); g.addColorStop(1, 'rgba(255,170,80,0)');
      x.fillStyle = g; x.beginPath(); x.arc(q.x, q.y, q.s * 4, 0, TAU); x.fill();
    },
  },
  stars: {
    count: 130,
    spawn(w, h, init) {
      if (Math.random() < 0.01) return { k: 1, x: R(0.2, 1) * w, y: R(0, 0.35) * h, t: init ? R(-6, 0) : R(-9, -3), len: R(80, 160) };
      return { k: 0, x: R(0, w), y: Math.pow(Math.random(), 1.6) * h * 0.85, s: R(0.5, 1.5), ph: R(0, TAU), sp: R(0.6, 2) };
    },
    update(q, dt) {
      if (q.k) { q.t += dt; return q.t < 1; }
      q.ph += q.sp * dt; return true;
    },
    draw(x, q) {
      if (q.k) {
        if (q.t < 0) return;
        const hx = q.x - q.t * 260, hy = q.y + q.t * 120, a = Math.sin(q.t * Math.PI);
        const g = x.createLinearGradient(hx, hy, hx + q.len, hy - q.len * 0.46);
        g.addColorStop(0, `rgba(255,250,230,${a})`); g.addColorStop(1, 'rgba(255,250,230,0)');
        x.strokeStyle = g; x.lineWidth = 1.2; x.beginPath(); x.moveTo(hx, hy); x.lineTo(hx + q.len, hy - q.len * 0.46); x.stroke();
        return;
      }
      x.fillStyle = `rgba(255,248,225,${0.35 + Math.sin(q.ph) * 0.3})`;
      x.beginPath(); x.arc(q.x, q.y, q.s, 0, TAU); x.fill();
    },
  },
};

class Weather {
  constructor(canvas, { effect = ['rain'], fps = 60, density = 1 } = {}) {
    this.c = canvas; this.x = canvas.getContext('2d');
    this.fps = reduce ? 0 : fps; this.density = density;
    this.effects = effect; this.sets = []; this.w = 0; this.h = 0;
    this.visible = false; this.last = 0; this.frames = 0; this.mStart = 0; this.onFps = null;
    this.tick = this.tick.bind(this);
    new ResizeObserver(() => this.resize()).observe(canvas);
    new IntersectionObserver(([e]) => { this.visible = e.isIntersecting; this.schedule(); }, { rootMargin: '80px' }).observe(canvas);
  }
  schedule() {
    if (this.visible && this.fps !== 0) { this.last = 0; this.mStart = 0; this.frames = 0; addTicker(this.tick); }
    else removeTicker(this.tick);
  }
  resize() {
    const r = this.c.getBoundingClientRect(), dpr = Math.min(devicePixelRatio || 1, 1.5);
    if (!r.width || !r.height) return;
    const first = !this.w;
    this.w = r.width; this.h = r.height;
    this.c.width = Math.round(r.width * dpr); this.c.height = Math.round(r.height * dpr);
    this.x.setTransform(dpr, 0, 0, dpr, 0, 0);
    if (first || this.sets.length === 0) this.populate();
    this.draw();
  }
  set(effect, density) {
    this.effects = effect;
    if (density != null) this.density = density;
    this.populate(); this.draw();
  }
  setFps(fps) { this.fps = reduce ? 0 : fps; this.schedule(); this.draw(); }
  populate() {
    if (!this.w) return;
    const area = (this.w * this.h) / (1280 * 720);
    this.sets = this.effects.map(name => {
      const E = EFFECTS[name];
      const n = Math.max(E.min || 0, Math.round(E.count * Math.min(area, 2.2) * this.density));
      return { E, p: Array.from({ length: n }, () => E.spawn(this.w, this.h, true)) };
    });
  }
  tick(now) {
    if (!this.last) { this.last = this.prev = now; this.mStart = now; this.acc = 0; return; }
    // 以累加器限制幀率，讓 8／15／30 FPS 的平均值準確
    const interval = this.fps > 0 && this.fps < 60 ? 1000 / this.fps : 0;
    this.acc = Math.min(this.acc + now - this.prev, 250); this.prev = now;
    if (this.acc < interval) return;
    this.acc = interval ? this.acc - interval : 0;
    const dt = Math.min((now - this.last) / 1000, 0.2);
    this.last = now;
    for (const { E, p } of this.sets)
      for (let i = 0; i < p.length; i++) if (E.update(p[i], dt, this.w, this.h) === false) p[i] = E.spawn(this.w, this.h, false);
    this.draw();
    this.frames++;
    if (now - this.mStart >= 1000) {
      const fps = Math.round(this.frames * 1000 / (now - this.mStart));
      this.frames = 0; this.mStart = now;
      if (this.onFps) this.onFps(fps);
    }
  }
  draw() {
    const { x, w, h } = this;
    if (!w) return;
    x.clearRect(0, 0, w, h);
    for (const { E, p } of this.sets) for (const q of p) E.draw(x, q);
  }
}

/* ============ 今日之景 ============ */
const hero = $('#hero');
const today = window.DayInkHero;
let heroWeather;
if (today) {
  const art = ART[today.key], d = today.date;
  hero.dataset.tone = art.dark ? 'dark' : 'light';
  document.body.classList.toggle('hero-dark', !!art.dark);
  $('#hero-img').alt = `${art.name}的水彩桌布：${art.desc}`;
  heroWeather = new Weather($('#hero-weather'), { effect: art.effect, density: 0.9 });
  const termName = TERMS[today.term - 1];
  $('#today-term').textContent = termName;
  const week = '日一二三四五六';
  $('#today-date').textContent = `${d.getFullYear()} 年 ${d.getMonth() + 1} 月 ${d.getDate()} 日　星期${week[d.getDay()]}`;
  $('#today-lunar').textContent = lunar(d);
  const topic = topicOf(d);
  if (topic) {
    const el = $('#today-topic');
    el.innerHTML = '<b></b><span></span>';
    el.firstChild.textContent = `今日日題．${topic[0]}`;
    el.lastChild.textContent = topic[1];
  }
  $('#today-note').textContent = art.name === termName
    ? '依你的裝置日期推算，桌布隨節氣更換。'
    : `畫面為${art.name}原畫，依你的裝置日期推算。`;
} else {
  heroWeather = new Weather($('#hero-weather'), { effect: ['rain'] });
}

function key(d) { return d.getFullYear() * 1e4 + (d.getMonth() + 1) * 100 + d.getDate(); }
function lunar(d) {
  const a = window.ALMANAC, y = d.getFullYear();
  if (!a || y < 2026 || y > 2035) return '';
  const k = key(d);
  let start = null;
  for (const m of a.months) { if (m[0] <= k) start = m; else break; }
  if (!start) return '';
  const s = String(start[0]);
  const from = new Date(+s.slice(0, 4), +s.slice(4, 6) - 1, +s.slice(6, 8));
  const day = Math.round((new Date(d.getFullYear(), d.getMonth(), d.getDate()) - from) / 864e5) + 1;
  const months = '正 二 三 四 五 六 七 八 九 十 十一 十二'.split(' ');
  const digits = '一二三四五六七八九';
  const dayName = day === 10 ? '初十' : day === 20 ? '二十' : day === 30 ? '三十' : '初十廿'[Math.floor(day / 10)] + digits[day % 10 - 1];
  return `農曆${start[2] ? '閏' : ''}${months[start[1] - 1]}月${dayName}`;
}
function topicOf(d) {
  const a = window.ALMANAC;
  if (!a) return null;
  // 與 App 的 Daily.Key 相同：以 2028 閏年換算年中第幾天
  const n = Math.round((new Date(2028, d.getMonth(), d.getDate()) - new Date(2028, 0, 1)) / 864e5);
  const line = a.topics[n];
  return line ? line.split('／') : null;
}

/* ============ 開場印章 ============ */
const intro = $('.intro');
const introPlaying = intro && !document.documentElement.classList.contains('no-intro');
if (introPlaying) {
  try { sessionStorage.setItem('dayink-intro', '1'); } catch (e) { /* private mode */ }
  setTimeout(() => intro.remove(), 1900);
} else if (intro) intro.remove();

/* ============ 進場動畫 ============ */
function setupReveal() {
  const groups = new Map();
  for (const el of $$('.reveal')) {
    const parent = el.parentElement;
    const i = groups.get(parent) || 0;
    groups.set(parent, i + 1);
    el.style.setProperty('--d', `${Math.min(i, 6) * 0.09}s`);
  }
  if (reduce || !('IntersectionObserver' in window)) {
    $$('.reveal, .ink-in').forEach(el => el.classList.add('in'));
    return;
  }
  const io = new IntersectionObserver(entries => {
    for (const e of entries) if (e.isIntersecting) {
      e.target.classList.add('in');
      io.unobserve(e.target);
      const num = e.target.querySelector('.num[data-count]');
      if (num) countUp(num);
    }
  }, { rootMargin: '0px 0px -8% 0px', threshold: 0.12 });
  $$('.reveal, .ink-in').forEach(el => io.observe(el));
}
function countUp(el) {
  const to = +el.dataset.count, t0 = performance.now(), dur = 1500;
  const step = now => {
    const t = clamp((now - t0) / dur, 0, 1), e = 1 - Math.pow(1 - t, 3);
    el.textContent = Math.round(to * e);
    if (t < 1) requestAnimationFrame(step);
  };
  el.textContent = '0';
  requestAnimationFrame(step);
}
setTimeout(setupReveal, introPlaying ? 900 : 0);

/* ============ 跑馬燈 ============ */
const track = $('.marquee-track');
if (track) track.textContent += track.textContent;

/* ============ 一年四季（sticky 捲動） ============ */
const seasons = $('#seasons');
const seasonWeather = new Weather($('#season-weather'), { effect: ART[STEPS[0]].effect, density: 0.8 });
const layers = $$('.screen .layer');
const termList = $('#term-list');
const tabs = $$('.season-tabs button');
let step = -1, shownKey = null, busy = false, pendingKey = null;

layers[0].src = src(STEPS[0]); layers[0].srcset = srcset(STEPS[0]);
layers[0].sizes = layers[1].sizes = '(max-width: 860px) 92vw, 60vw';
shownKey = STEPS[0];

function showStep(i) {
  if (i === step) return;
  step = i;
  const k = STEPS[i], s = Math.floor(i / 3), art = ART[k];
  const S = SEASONS[s];
  seasons.style.setProperty('--tint', S.tint);
  seasons.style.setProperty('--accent', S.accent);
  $('#season-big').textContent = S.name;
  $('#term-no').textContent = String(i + 1).padStart(2, '0');
  termList.innerHTML = '';
  STEPS.slice(s * 3, s * 3 + 3).forEach((key, j) => {
    const li = document.createElement('li');
    li.textContent = ART[key].name;
    li.className = s * 3 + j === i ? 'active' : '';
    li.addEventListener('click', () => goStep(s * 3 + j));
    termList.append(li);
  });
  const desc = $('#term-desc');
  desc.innerHTML = '<small></small><span></span>';
  desc.firstChild.textContent = `${S.name}．${art.name}`;
  desc.lastChild.textContent = art.desc;
  desc.classList.remove('swap'); void desc.offsetWidth; desc.classList.add('swap');
  $('#monitor-caption').textContent = `桌面預覽：${art.name}，${art.desc}`;
  tabs.forEach((t, j) => { t.setAttribute('aria-selected', String(j === s)); t.tabIndex = j === s ? 0 : -1; });
  seasonWeather.set(art.effect);
  swapTo(k);
  const next = STEPS[i + 1];
  if (next) { const im = new Image(); im.srcset = srcset(next); im.sizes = layers[0].sizes; im.src = src(next); }
}

function swapTo(k) {
  // 動畫進行中一律記下最新請求，包含捲回目前顯示的那張
  if (busy) { pendingKey = k; return; }
  if (k === shownKey) return;
  busy = true;
  const front = layers.find(l => l.classList.contains('is-front'));
  const back = layers.find(l => l !== front);
  back.srcset = srcset(k); back.src = src(k);
  const go = () => {
    if (reduce) { finish(); return; }
    back.style.setProperty('--mx', `${R(40, 80)}%`);
    back.style.setProperty('--my', `${R(30, 65)}%`);
    back.classList.add('entering');
    back.addEventListener('animationend', finish, { once: true });
  };
  function finish() {
    back.classList.remove('entering');
    back.classList.add('is-front');
    front.classList.remove('is-front');
    shownKey = k; busy = false;
    if (pendingKey && pendingKey !== shownKey) { const p = pendingKey; pendingKey = null; swapTo(p); }
    else pendingKey = null;
  }
  (back.decode ? back.decode() : Promise.resolve()).then(go, go);
}

function seasonProgress() {
  const r = seasons.getBoundingClientRect();
  const span = r.height - innerHeight;
  return clamp(-r.top / span, 0, 0.9999);
}
function goStep(i) {
  i = clamp(i, 0, STEPS.length - 1);
  const top = seasons.getBoundingClientRect().top + scrollY;
  const span = seasons.offsetHeight - innerHeight;
  scrollTo({ top: top + span * ((i + 0.5) / STEPS.length), behavior: reduce ? 'auto' : 'smooth' });
}
tabs.forEach((t, j) => {
  t.addEventListener('click', () => goStep(j * 3));
  t.addEventListener('keydown', e => {
    const d = e.key === 'ArrowRight' ? 1 : e.key === 'ArrowLeft' ? -1 : 0;
    if (!d) return;
    e.preventDefault();
    const n = (j + d + 4) % 4;
    tabs[n].focus(); goStep(n * 3);
  });
});
// 觸控：在螢幕上左右滑動切換節氣
let sx = null;
$('#monitor').addEventListener('pointerdown', e => { sx = e.clientX; });
$('#monitor').addEventListener('pointerup', e => {
  if (sx == null) return;
  const dx = e.clientX - sx; sx = null;
  if (Math.abs(dx) > 50) goStep(step + (dx < 0 ? 1 : -1));
});

function updateClock() {
  const d = new Date();
  $('#tb-clock').textContent = `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`;
}
updateClock(); setInterval(updateClock, 30000);

/* ============ 畫風對照 ============ */
const compare = $('#compare');
const range = $('input', compare);
const setPos = v => compare.style.setProperty('--pos', `${v}%`);
range.addEventListener('input', () => setPos(range.value));
if (!reduce) {
  // 進入視窗時，分隔線輕掃一次，提示可以拖曳
  new IntersectionObserver(([e], io) => {
    if (!e.isIntersecting) return;
    io.disconnect();
    const t0 = performance.now();
    const sweep = now => {
      const t = clamp((now - t0) / 1800, 0, 1);
      const v = 55 + Math.sin(t * TAU) * 22 * (1 - t);
      setPos(v); range.value = v;
      if (t < 1) requestAnimationFrame(sweep);
    };
    setTimeout(() => requestAnimationFrame(sweep), 500);
  }, { threshold: 0.6 }).observe(compare);
}

/* ============ 播放模式示範 ============ */
const MODES = {
  0: { name: '靜止', density: 0.6, effect: ['rain'], desc: '水珠和水紋停在固定位置，光影全天一致。跨日仍會更新每日內容。' },
  8: { name: '節能', density: 0.5, effect: ['rain'], desc: '疏雨和水紋持續變化。這是預設模式。' },
  15: { name: '均衡', density: 0.8, effect: ['rain', 'fog'], desc: '增加水滴和漣漪，遠處的霧氣更有層次。' },
  30: { name: '細緻', density: 1.2, effect: ['rain', 'fog', 'pink'], desc: '雨絲更密，水彩版另有飄落的花瓣。' },
};
const fpsWeather = new Weather($('#fps-weather'), { effect: MODES[8].effect, fps: 8, density: MODES[8].density });
const fpsValue = $('#fps-value');
fpsWeather.onFps = f => { fpsValue.textContent = f; };
function setMode(f) {
  const m = MODES[f];
  fpsWeather.set(m.effect, m.density);
  fpsWeather.setFps(f);
  fpsValue.textContent = reduce ? 0 : f;
  $('#fps-mode').textContent = m.name;
  $('#fps-desc').textContent = reduce && f !== 0 ? `${m.desc}（你的系統偏好減少動態，示範維持靜止。）` : m.desc;
}
$$('.fps-control input').forEach(r => r.addEventListener('change', () => setMode(+r.value)));
setMode(8);

/* ============ 節日卡片 ============ */
new Weather($('#night-weather'), { effect: ['stars', 'embers'], density: 0.7 });
if (hover && !reduce) {
  for (const card of $$('[data-tilt]')) {
    card.addEventListener('pointermove', e => {
      const r = card.getBoundingClientRect();
      const px = (e.clientX - r.left) / r.width - 0.5, py = (e.clientY - r.top) / r.height - 0.5;
      card.style.setProperty('--ry', `${px * 12}deg`);
      card.style.setProperty('--rx', `${-py * 10}deg`);
      card.style.setProperty('--px', `${-px * 4}%`);
      card.style.setProperty('--py', `${-py * 4}%`);
      card.style.setProperty('--gx', `${(px + 0.5) * 100}%`);
      card.style.setProperty('--gy', `${(py + 0.5) * 100}%`);
    });
    card.addEventListener('pointerleave', () => {
      for (const p of ['--rx', '--ry', '--px', '--py']) card.style.removeProperty(p);
    });
  }
}

/* ============ 捲動：頁首、視差、四季、墨線 ============ */
const header = $('.site-header');
const parallax = $$('[data-speed]');
const lineWrap = $('.steps-wrap'), linePath = $('.steps-line path');
let lastY = scrollY, ticking = false;

function onScroll() {
  ticking = false;
  const y = scrollY;
  header.classList.toggle('scrolled', y > 40);
  header.classList.toggle('hide', y > innerHeight && y > lastY + 4);
  if (y < lastY - 4) header.classList.remove('hide');
  lastY = y;

  const p = seasonProgress();
  showStep(Math.floor(p * STEPS.length));
  const sp = p * 4;
  tabs.forEach((t, j) => t.style.setProperty('--p', clamp(sp - j, 0, 1).toFixed(3)));

  if (!reduce && innerWidth > 860) {
    for (const el of parallax) {
      const r = el.parentElement.getBoundingClientRect();
      const off = (r.top + r.height / 2 - innerHeight / 2) * +el.dataset.speed;
      el.style.transform = `translate3d(0,${off.toFixed(1)}px,0)`;
    }
  }
  if (lineWrap) {
    const r = lineWrap.getBoundingClientRect();
    const t = reduce ? 1 : clamp((innerHeight * 0.8 - r.top) / r.height, 0, 1);
    linePath.style.setProperty('--draw', (1 - t).toFixed(3));
  }
}
addEventListener('scroll', () => { if (!ticking) { ticking = true; requestAnimationFrame(onScroll); } }, { passive: true });
addEventListener('resize', onScroll);
onScroll();
})();
