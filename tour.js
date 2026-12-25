'use strict';

// Marker and detail rectangles in the 1920 × 1080 screenshot.
const parts = [
  [1052, 72, 665, 0, 780, 40],
  [262, 350, 5, 246, 214, 216],
  [318, 634, 5, 602, 280, 66],
  [330, 860, 5, 668, 290, 402],
  [1676, 733, 1712, 630, 206, 206],
  [1636, 950, 1672, 832, 246, 244],
  [1474, 150, 1510, 0, 410, 218]
];
const scene = document.querySelector('#scene');
const art = document.querySelector('#art');
const zoom = document.querySelector('#zoom');
const crop = document.querySelector('#crop');
const narrow = matchMedia('(max-width: 780px)');
const entries = [...document.querySelectorAll('ol li')];
const pins = [];
let current = -1;
let pinned = -1;

function positionDetail() {
  if (current < 0) return;
  const [mx, my, x, y, w, h] = parts[current];
  const dial = current === 4 || current === 5;
  zoom.classList.toggle('dial', dial);
  zoom.classList.toggle('strip', current === 0);
  zoom.classList.toggle('card', current === 6);
  crop.style.width = '';
  const width = crop.clientWidth;
  const scale = Math.min(width / w, 2.15, (narrow.matches ? 335 : scene.clientHeight * .67) / h);
  const height = Math.ceil(h * scale);
  crop.style.width = Math.floor(w * scale) + 'px';
  const dx = x * scale;
  crop.style.height = height + 'px';
  crop.style.backgroundSize = 1920 * scale + 'px auto';
  crop.style.backgroundPosition = -dx + 'px ' + (-y * scale) + 'px';
  if (narrow.matches) return;
  const k = art.clientWidth / 1920;
  let left = mx < 971 ? mx * k + 45 : mx * k - zoom.offsetWidth - 45;
  let top = my * k - zoom.offsetHeight / 2;
  if (dial) {
    left = 1600 * k - zoom.offsetWidth;
    top = 1040 * k - zoom.offsetHeight;
  } else if (current === 0) {
    left = (art.clientWidth - zoom.offsetWidth) / 2;
    top = 156 * k;
  }
  zoom.style.left = Math.max(6, Math.min(left, art.clientWidth - zoom.offsetWidth - 6)) + 'px';
  zoom.style.top = Math.max(6, Math.min(top, art.clientHeight - zoom.offsetHeight - 6)) + 'px';
}

function show(index) {
  current = index;
  entries.forEach((entry, i) => {
    entry.classList.toggle('on', index === i);
    pins[i].classList.toggle('on', index === i);
    pins[i].setAttribute('aria-pressed', pinned === i);
    entry.querySelector('button').setAttribute('aria-pressed', pinned === i);
  });
  zoom.hidden = index < 0;
  if (zoom.hidden) return;
  zoom.querySelector('strong').textContent = (index + 1) + ' · ' + entries[index].querySelector('b').textContent;
  positionDetail();
}

function select(index) {
  pinned = index;
  show(index);
  const hash = index < 0 ? '' : '#hud-' + (index + 1);
  if (location.hash !== hash) history.replaceState(null, '', location.pathname + location.search + hash);
}

function bind(button, i) {
  button.type = 'button';
  button.setAttribute('aria-pressed', 'false');
  button.addEventListener('pointerenter', event => {
    if (event.pointerType === 'mouse' && !narrow.matches) show(i);
  });
  button.addEventListener('pointerleave', () => {
    if (!narrow.matches) show(pinned);
  });
  button.addEventListener('focus', () => {
    if (button.matches(':focus-visible') && !narrow.matches) show(i);
  });
  button.addEventListener('blur', () => show(pinned));
  button.addEventListener('click', () => {
    select(pinned === i ? -1 : i);
    if (pinned < 0) return;
    const box = zoom.getBoundingClientRect();
    if (box.top < 0 || box.bottom > innerHeight) zoom.scrollIntoView({block: 'center'});
  });
}

entries.forEach((entry, i) => {
  const button = document.createElement('button');
  button.append(...entry.childNodes);
  entry.append(button);
  bind(button, i);

  const [x, y, left, top, width, height] = parts[i];
  const pin = document.createElement('button');
  pin.className = 'pin';
  pin.textContent = i + 1;
  pin.setAttribute('aria-label', (i + 1) + '. ' + entry.querySelector('b').textContent);
  pin.style.left = x / 1920 * 100 + '%';
  pin.style.top = y / 1080 * 100 + '%';
  scene.append(pin);
  pins.push(pin);
  bind(pin, i);

  // Make the outlined HUD area work just like its numbered marker.
  const regions = [[left, top, width, height]];
  for (const [a, b, w, h] of regions) {
    const target = document.createElement('div');
    target.setAttribute('aria-hidden', 'true');
    target.style.cssText = 'position:absolute;cursor:pointer;left:' + a / 1920 * 100 +
      '%;top:' + b / 1080 * 100 + '%;width:' + w / 1920 * 100 + '%;height:' + h / 1080 * 100 + '%';
    target.addEventListener('pointerenter', event => {
      if (event.pointerType === 'mouse' && !narrow.matches) show(i);
    });
    target.addEventListener('pointerleave', () => show(pinned));
    target.addEventListener('click', () => pin.click());
    scene.append(target);
  }
});

function fromLink() {
  const match = location.hash.match(/^#(?:hud|convoy)-([1-9])$/);
  pinned = match ? Number(match[1]) - 1 : -1;
  show(pinned);
}
document.querySelector('#instruction').hidden = false;
document.addEventListener('keydown', e => { if (e.key === 'Escape') select(-1) });
document.addEventListener('click', e => {
  if (e.target === art || !e.target.closest('button,#scene,a')) select(-1);
});
window.addEventListener('hashchange', fromLink);
window.addEventListener('resize', positionDetail);
fromLink();
