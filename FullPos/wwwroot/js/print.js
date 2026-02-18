window.printInvoice = function (invoiceHtml) {
    var printWindow = window.open('', '_blank');
    printWindow.document.open();
    printWindow.document.write(`
        <html dir="rtl">
        <head>
            <title>طباعة</title>
            <style>
                body { font-family: 'Segoe UI', sans-serif; margin: 20px; }
                .title { font-size: 20px; font-weight: bold; margin-bottom: 10px; }
                table { width: 100%; border-collapse: collapse; margin-top: 10px; }
                th, td { border: 1px solid #ccc; padding: 8px; text-align: center; }
            </style>
        </head>
        <body onload="window.print(); window.close();">
            ${invoiceHtml}
        </body>
        </html>
    `);
    printWindow.document.close();
};
