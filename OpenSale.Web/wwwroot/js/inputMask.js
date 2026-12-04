const maskInstances = {};

window.mask = function (elementId, maskPattern) {
    const element = document.getElementById(elementId);
    if (element) {
        const mask = IMask(element, {
            mask: maskPattern,
        });
        
        maskInstances[elementId] = mask;
        
        mask.on('accept', function () {}); 
    }
};

window.getUnmaskedValue = function (elementId) {
    const mask = maskInstances[elementId];
    if (mask) {
        return mask.unmaskedValue;
    }
    const element = document.getElementById(elementId);
    return element ? element.value : "";
};

window.updateMaskValue = function (elementId, value) {
    const mask = maskInstances[elementId];
    if (mask) {
        mask.value = value; 
    }
};