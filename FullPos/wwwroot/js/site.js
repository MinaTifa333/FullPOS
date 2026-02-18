function printInvoice(htmlContent) {
    var printWindow = window.open('', '_blank', 'width=800,height=600');
    printWindow.document.write(htmlContent);
    printWindow.document.close();
    printWindow.focus();
    printWindow.print();
    printWindow.close();
}

window.performExternalLogin = function (provider, returnUrl) {
    var form = document.createElement('form');
    form.method = 'POST';
    form.action = '/Account/PerformExternalLogin';
    form.target = '_blank';  // <--- هذا السطر الجديد المهم جدًا!

    var providerInput = document.createElement('input');
    providerInput.type = 'hidden';
    providerInput.name = 'provider';
    providerInput.value = provider;
    form.appendChild(providerInput);

    var returnUrlInput = document.createElement('input');
    returnUrlInput.type = 'hidden';
    returnUrlInput.name = 'returnUrl';
    returnUrlInput.value = returnUrl || '/';
    form.appendChild(returnUrlInput);

    document.body.appendChild(form);
    form.submit();
};