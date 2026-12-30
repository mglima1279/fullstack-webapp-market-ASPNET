// @ts-nocheck
const formatoBR = /^-?(\d+|\d{1,3}(\.\d{3})+)(,\d+)?$/;
const paraNumero = v => Number(v.replace(/\./g, '').replace(',', '.'));

$.validator.methods.number = function (value, element) {
    return this.optional(element) || formatoBR.test(value);
};

$.validator.methods.range = function (value, element, param) {
    const n = paraNumero(value);
    return this.optional(element) || (n >= param[0] && n <= param[1]);
};