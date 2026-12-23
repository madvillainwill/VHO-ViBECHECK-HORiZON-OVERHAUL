'use strict';

// One panel at a time, like the start menu. Without this script every panel is simply on the page.
(() => {
  const nav = document.querySelector('nav');
  const links = [...nav.querySelectorAll('a[href^="#"]')];
  const panels = links.map(a => document.querySelector(a.getAttribute('href')));
  const comet = nav.querySelector('.comet');
  const calm = matchMedia('(prefers-reduced-motion: reduce)');
  let open = -1;

  function show(index, fly) {
    if (index === open) return;
    const from = open < 0 ? 0 : links[open].parentElement.offsetTop;
    const row = links[index].parentElement;
    const to = row.offsetTop + row.offsetHeight / 2;
    open = index;
    links.forEach((a, i) => {
      a.parentElement.classList.toggle('on', i === index);
      if (i === index) a.setAttribute('aria-current', 'true'); else a.removeAttribute('aria-current');
      panels[i].hidden = i !== index;
    });
    nav.style.setProperty('--at', to + 'px');
    window.dispatchEvent(new Event('resize'));
    if (!fly || calm.matches || !comet.animate) return;
    comet.classList.toggle('up', to < from);
    comet.animate([{top: from + 'px', opacity: 1}, {top: to + 'px', opacity: 1, offset: .8}, {top: to + 'px', opacity: 0}], {duration: 420, easing: 'cubic-bezier(.3,.7,.3,1)'});
    panels[index].animate([{opacity: 0, transform: 'translateX(-14px)'}, {opacity: 1, transform: 'none'}], {duration: 260, delay: 120, fill: 'backwards', easing: 'ease-out'});
  }
  function fromLink(fly) {
    const hash = /^#(?:hud|convoy)-\d$/.test(location.hash) ? '#hud' : location.hash;
    show(Math.max(0, links.findIndex(a => a.getAttribute('href') === hash)), fly);
  }
  links.forEach((a, i) => a.addEventListener('click', event => {
    event.preventDefault();
    show(i, true);
    history.replaceState(null, '', a.getAttribute('href'));
    if (matchMedia('(max-width: 820px)').matches) panels[i].scrollIntoView({behavior: calm.matches ? 'auto' : 'smooth', block: 'start'});
  }));
  nav.addEventListener('keydown', event => {
    const all = [...nav.querySelectorAll('a')], at = all.indexOf(document.activeElement);
    const step = {ArrowDown: 1, ArrowUp: -1}[event.key];
    if (!step || at < 0) return;
    event.preventDefault();
    all[(at + step + all.length) % all.length].focus();
  });
  document.body.classList.add('live');
  window.addEventListener('hashchange', () => fromLink(true));
  fromLink(false);
})();
