// Source - https://stackoverflow.com/a
// Posted by raphadesa, modified by community. See post 'Timeline' for change history
// Retrieved 2025-11-19, License - CC BY-SA 4.0

window.mask = (id, mask) => {
  var customMask = IMask(document.getElementById(id), {
    mask: mask,
  });
};
