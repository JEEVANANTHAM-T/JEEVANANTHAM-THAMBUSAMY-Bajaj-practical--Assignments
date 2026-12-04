/* Animation layer. Runs after script.js. Everything stays visible if this fails. */
(function () {
  'use strict';
  const d = document, $ = s => d.querySelector(s), $$ = s => [...d.querySelectorAll(s)];
  const rm = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const fine = matchMedia('(hover:hover) and (pointer:fine)').matches;
  d.documentElement.classList.add('js-anim');

  // Preloader, then hero entrance
  const pre = $('#pre'), t0 = performance.now();
  const go = () => { pre.classList.add('go'); d.body.classList.add('ready'); };
  addEventListener('load', () => setTimeout(go, rm ? 0 : Math.max(0, 1200 - (performance.now() - t0))));
  setTimeout(go, 3500);

  // Hero stagger
  $$('.hero-badge,.hero-title,.hero-description,.hero-actions,.hero-trust').forEach((el, i) => {
    el.classList.add('hero-s'); el.style.setProperty('--i', i);
  });

  // Different reveal style per section
  const pv = ['flip-up', 'zoom-in', 'rotate-in'];
  $$('.products-section .row > [data-animate]').forEach((el, i) => el.dataset.animate = pv[i % 3]);
  $$('.why-section .row > [data-animate]').forEach((el, i) => el.dataset.animate = i % 2 ? 'blur-in' : 'zoom-in');

  // Ticker
  const tr = $('.marquee .track'); if (tr) tr.innerHTML += tr.innerHTML;

  // Hero blobs
  const hero = $('.hero-section');
  if (hero && !rm) ['b1', 'b2'].forEach(c => { const b = d.createElement('div'); b.className = 'blob ' + c; hero.prepend(b); });

  // Pointer effects (desktop only)
  if (fine && !rm) {
    $$('.product-card,.feature-card,.stat-item').forEach(c => {
      c.classList.add('tilt');
      c.addEventListener('pointermove', e => {
        const r = c.getBoundingClientRect(), x = (e.clientX - r.left) / r.width, y = (e.clientY - r.top) / r.height;
        c.style.transition = 'transform .12s ease-out';
        c.style.transform = `perspective(900px) rotateX(${(.5 - y) * 10}deg) rotateY(${(x - .5) * 12}deg) translateY(-6px)`;
        c.style.setProperty('--mx', x * 100 + '%'); c.style.setProperty('--my', y * 100 + '%');
      });
      c.addEventListener('pointerleave', () => { c.style.transition = 'transform .5s ease'; c.style.transform = ''; });
    });
    $$('.btn-primary-custom,.btn-cta,.hero-actions .btn').forEach(b => {
      b.addEventListener('pointermove', e => {
        const r = b.getBoundingClientRect();
        b.style.transform = `translate(${(e.clientX - r.left - r.width / 2) * .25}px,${(e.clientY - r.top - r.height / 2) * .35}px)`;
      });
      b.addEventListener('pointerleave', () => b.style.transform = '');
    });
    const g = $('#glow');
    addEventListener('pointermove', e => { g.style.transform = `translate(${e.clientX - 190}px,${e.clientY - 190}px)`; g.style.opacity = 1; }, { passive: true });
  }

  // Scroll-linked motion: progress bar, hero parallax, image parallax, ticker skew
  const bar = $('#progress'), hc = $('.hero-content'), mq = $('.marquee'), im = $$('.about-img');
  let last = scrollY, queued = false;
  function frame() {
    queued = false;
    const y = scrollY, max = d.documentElement.scrollHeight - innerHeight, v = y - last; last = y;
    bar.style.transform = `scaleX(${max ? y / max : 0})`;
    if (rm) return;
    if (hc && y < innerHeight * 1.2) {
      hc.style.transform = `translateY(${y * .25}px)`;
      hc.style.opacity = Math.max(0, 1 - y / (innerHeight * .9));
    }
    im.forEach(el => {
      const r = el.getBoundingClientRect();
      if (r.bottom > 0 && r.top < innerHeight) el.style.transform = `translate3d(0,${(r.top + r.height / 2 - innerHeight / 2) * -.07}px,0) scale(1.14)`;
    });
    if (mq) mq.style.transform = `skewY(${Math.max(-3, Math.min(3, v * .08))}deg)`;
  }
  addEventListener('scroll', () => { if (!queued) { queued = true; requestAnimationFrame(frame); } }, { passive: true });
  frame();

  // Particle network in hero
  const cv = $('#fx');
  if (cv && !rm) {
    const c = cv.getContext('2d'), m = { x: -999, y: -999 };
    let W, H, P = [], on = true, run = false;
    const size = () => {
      W = cv.width = cv.offsetWidth; H = cv.height = cv.offsetHeight;
      P = Array.from({ length: Math.min(70, W / 18 | 0) }, () => ({ x: Math.random() * W, y: Math.random() * H, vx: (Math.random() - .5) * .4, vy: (Math.random() - .5) * .4, r: Math.random() * 2 + 1 }));
    };
    size(); addEventListener('resize', size);
    hero.addEventListener('pointermove', e => { const r = cv.getBoundingClientRect(); m.x = e.clientX - r.left; m.y = e.clientY - r.top; });
    function loop() {
      if (!on) { run = false; return; } run = true;
      c.clearRect(0, 0, W, H);
      for (const p of P) {
        p.x += p.vx; p.y += p.vy;
        if (p.x < 0 || p.x > W) p.vx *= -1; if (p.y < 0 || p.y > H) p.vy *= -1;
        const dx = p.x - m.x, dy = p.y - m.y; if (dx * dx + dy * dy < 14400) { p.x += dx * .01; p.y += dy * .01; }
        c.beginPath(); c.arc(p.x, p.y, p.r, 0, 6.283); c.fillStyle = 'rgba(72,202,228,.8)'; c.fill();
      }
      for (let i = 0; i < P.length; i++) for (let j = i + 1; j < P.length; j++) {
        const a = P[i], b = P[j], dx = a.x - b.x, dy = a.y - b.y, dd = dx * dx + dy * dy;
        if (dd < 14000) { c.strokeStyle = `rgba(72,202,228,${.25 * (1 - dd / 14000)})`; c.beginPath(); c.moveTo(a.x, a.y); c.lineTo(b.x, b.y); c.stroke(); }
      }
      requestAnimationFrame(loop);
    }
    new IntersectionObserver(([e]) => { on = e.isIntersecting; if (on && !run) loop(); }).observe(cv);
  }
})();

/* ===== Layer 2 ===== */
(function () {
  'use strict';
  const d = document, $ = s => d.querySelector(s), $$ = s => [...d.querySelectorAll(s)];
  const rm = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const fine = matchMedia('(hover:hover) and (pointer:fine)').matches;
  const clamp = (v, a = 0, b = 1) => Math.min(b, Math.max(a, v));

  // Typewriter headline line
  const ty = $('#typed');
  if (ty && !rm) {
    const ph = ['personal ambitions', 'business aspirations', 'everyday purchases', 'long-term savings'];
    let i = 0, j = 0, del = false;
    (function t() {
      const w = ph[i]; ty.textContent = w.slice(0, j);
      if (!del && j === w.length) { del = true; return setTimeout(t, 1600); }
      if (del && j === 0) { del = false; i = (i + 1) % ph.length; }
      j += del ? -1 : 1; setTimeout(t, del ? 35 : 70);
    })();
  }

  // Rising ₹ and % symbols in hero
  const hero = $('.hero-section');
  if (hero && !rm) {
    const sy = ['₹', '₹', '%', '◆', '₹', '%'];
    for (let k = 0; k < 14; k++) {
      const s = d.createElement('span'); s.className = 'coin'; s.textContent = sy[k % 6];
      s.style.cssText = `left:${Math.random() * 100}%;font-size:${14 + Math.random() * 30}px;animation-duration:${9 + Math.random() * 10}s;animation-delay:${-Math.random() * 15}s`;
      hero.prepend(s);
    }
  }

  // Words light up as you scroll
  const st = $('#stmt'), sec = $('.statement'); let words = [];
  if (st) { st.innerHTML = st.textContent.trim().split(/\s+/).map(w => `<span>${w}</span>`).join(' '); words = [...st.children]; }

  // Pinned horizontal showcase
  const hs = $('.hs'), trk = $('.hs-track'), hb = $('.hs-bar i'), cards = $$('.hs-card');
  if (hs && rm) hs.classList.add('static');
  function upd() {
    if (sec) {
      const p = clamp((innerHeight * .85 - sec.getBoundingClientRect().top) / (innerHeight * .6));
      words.forEach((w, i) => w.classList.toggle('on', rm || i / words.length < p));
    }
    if (hs && trk && !rm) {
      const r = hs.getBoundingClientRect(), p = clamp(-r.top / (r.height - innerHeight));
      trk.style.transform = `translate3d(${-p * Math.max(0, trk.scrollWidth - innerWidth)}px,0,0)`;
      hb.style.transform = `scaleX(${p})`;
      cards.forEach(c => {
        const b = c.getBoundingClientRect(), dist = clamp(Math.abs(b.left + b.width / 2 - innerWidth / 2) / innerWidth, 0, .6);
        c.style.transform = `scale(${1 - dist * .22})`; c.style.opacity = 1 - dist * .6;
      });
    }
  }
  let q = false;
  const req = () => { if (!q) { q = true; requestAnimationFrame(() => { q = false; upd(); }); } };
  addEventListener('scroll', req, { passive: true }); addEventListener('resize', req); upd();

  // EMI calculator (illustrative, user-entered rate)
  const ea = $('#ea');
  if (ea) {
    const f = n => '₹' + Math.round(n).toLocaleString('en-IN');
    const roll = (el, to) => {
      const from = el._c || 0, t0 = performance.now(); el._to = to;
      (function s(t) {
        if (el._to !== to) return;
        const p = rm ? 1 : clamp((t - t0) / 600);
        el._c = from + (to - from) * (1 - Math.pow(1 - p, 3)); el.textContent = f(el._c);
        if (p < 1) requestAnimationFrame(s);
      })(t0);
    };
    const calc = () => {
      const P = +ea.value, r = +$('#er').value / 1200, n = +$('#et').value * 12;
      const emi = P * r * Math.pow(1 + r, n) / (Math.pow(1 + r, n) - 1), tot = emi * n;
      $('#eaV').textContent = f(P); $('#erV').textContent = $('#er').value + '%'; $('#etV').textContent = $('#et').value + ' yr';
      roll($('#emiV'), emi); roll($('#intV'), tot - P); roll($('#totV'), tot);
      $('#dP').style.strokeDasharray = `${P / tot * 301.6} 301.6`;
    };
    ['ea', 'er', 'et'].forEach(id => $('#' + id).addEventListener('input', calc)); calc();
  }

  // Cursor ring
  const ring = $('#ring');
  if (ring && fine && !rm) {
    let x = 0, y = 0, tx = 0, ty2 = 0, big = false;
    addEventListener('pointermove', e => { tx = e.clientX; ty2 = e.clientY; ring.style.opacity = 1; }, { passive: true });
    d.addEventListener('pointerover', e => { big = !!e.target.closest('a,button,.tilt,input'); ring.style.background = big ? 'rgba(13,110,253,.12)' : 'transparent'; });
    (function m() { x += (tx - x) * .18; y += (ty2 - y) * .18; ring.style.transform = `translate(${x - 18}px,${y - 18}px) scale(${big ? 1.8 : 1})`; requestAnimationFrame(m); })();
  }

  // Confetti burst on button clicks
  d.addEventListener('click', e => {
    const b = e.target.closest('.btn'); if (!b || rm) return;
    const cols = ['#0d6efd', '#00b4d8', '#fbbf24', '#2dd4bf', '#ffffff'];
    for (let i = 0; i < 26; i++) {
      const s = d.createElement('i'); s.className = 'cf';
      s.style.cssText = `left:${e.clientX}px;top:${e.clientY}px;background:${cols[i % 5]}`; d.body.appendChild(s);
      const a = Math.random() * 6.283, v = 60 + Math.random() * 130;
      s.animate([{ transform: 'translate(0,0) rotate(0)', opacity: 1 },
        { transform: `translate(${Math.cos(a) * v}px,${Math.sin(a) * v + 70}px) rotate(${Math.random() * 720}deg)`, opacity: 0 }],
        { duration: 900 + Math.random() * 500, easing: 'cubic-bezier(.2,.8,.3,1)' }).onfinish = () => s.remove();
    }
  });

  // Section labels scramble in
  if (!rm && 'IntersectionObserver' in window) {
    const ob = new IntersectionObserver(es => es.forEach(e => {
      if (!e.isIntersecting) return; ob.unobserve(e.target);
      const el = e.target, txt = el.textContent, L = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'; let n = 0;
      const iv = setInterval(() => {
        el.textContent = txt.split('').map((c, i) => c === ' ' || i < n ? c : L[Math.random() * 26 | 0]).join('');
        if (n++ >= txt.length) { el.textContent = txt; clearInterval(iv); }
      }, 35);
    }), { threshold: .6 });
    $$('.section-label').forEach(el => { if (!el.children.length) ob.observe(el); });
  }
})();
