'use strict';

// Local demonstration only. Coordinates are fractions of the space each label can travel.
(() => {
  const get = id => document.getElementById(id);
  const stage = get('stage');
  const item = get('item');
  const size = get('size');
  const visible = get('visible');
  const clamp = n => Math.max(0, Math.min(1, n));
  const labels = [
    ['Skill feed', .975, .27],
    ['Compass', .5, .04],
    ['Car card', .975, .05],
    ['Convoy', .025, .05],
    ['Minimap', .025, .935],
    ['Speedometer', .975, .935]
  ];
  const blocks = labels.map(([name, x, y], index) => {
    const button = document.createElement('button');
    button.className = 'block';
    button.type = 'button';
    button.textContent = name;
    stage.append(button);
    item.add(new Option(name, index));
    const initial = {x, y, size: 100, visible: true};
    const block = {button, initial, ...initial};
    let grab;

    button.addEventListener('focus', () => choose(index));
    button.addEventListener('click', () => choose(index));
    button.addEventListener('pointerdown', event => {
      if (event.button !== 0 || !event.isPrimary) return;
      choose(index);
      const box = button.getBoundingClientRect();
      grab = {x: event.clientX - box.left, y: event.clientY - box.top};
      button.setPointerCapture(event.pointerId);
    });
    button.addEventListener('pointermove', event => {
      if (!grab || !button.hasPointerCapture(event.pointerId)) return;
      const box = stage.getBoundingClientRect();
      block.x = clamp((event.clientX - box.left - grab.x) / (box.width - button.offsetWidth));
      block.y = clamp((event.clientY - box.top - grab.y) / (box.height - button.offsetHeight));
      draw(block);
    });
    button.addEventListener('lostpointercapture', () => { grab = null; });
    button.addEventListener('keydown', event => {
      const d = {ArrowLeft: [-1,0], ArrowRight: [1,0], ArrowUp: [0,-1], ArrowDown: [0,1]}[event.key];
      if (!d) return;
      event.preventDefault();
      const step = event.shiftKey ? .05 : .01;
      block.x = clamp(block.x + step * d[0]);
      block.y = clamp(block.y + step * d[1]);
      draw(block);
    });
    button.addEventListener('wheel', event => {
      if (event.ctrlKey || event.metaKey) return;
      event.preventDefault();
      choose(index);
      size.value = block.size - Math.sign(event.deltaY) * 5;
      resize();
    }, {passive: false});
    return block;
  });

  function draw(block) {
    const {button, x, y} = block;
    button.hidden = !block.visible;
    button.style.fontSize = Math.max(10, stage.clientWidth * .0136) * block.size / 100 + 'px';
    button.style.left = (stage.clientWidth - button.offsetWidth) * x + 'px';
    button.style.top = (stage.clientHeight - button.offsetHeight) * y + 'px';
    button.setAttribute('aria-pressed', block === blocks[item.selectedIndex]);
  }

  function choose(index) {
    item.selectedIndex = index;
    visible.checked = blocks[index].visible;
    size.value = blocks[index].size;
    get('percent').value = size.value + '%';
    blocks.forEach(draw);
  }

  function resize() {
    const block = blocks[item.selectedIndex];
    block.size = size.valueAsNumber;
    get('percent').value = block.size + '%';
    draw(block);
  }

  item.onchange = () => choose(item.selectedIndex);
  size.oninput = resize;
  visible.onchange = () => {
    const block = blocks[item.selectedIndex];
    block.visible = visible.checked;
    draw(block);
  };
  get('resetItem').onclick = () => {
    const block = blocks[item.selectedIndex];
    Object.assign(block, block.initial);
    choose(item.selectedIndex);
  };
  get('resetAll').onclick = () => {
    blocks.forEach(block => Object.assign(block, block.initial));
    choose(0);
  };
  new ResizeObserver(() => blocks.forEach(draw)).observe(stage);
  choose(0);
})();
