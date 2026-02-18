// wwwroot/js/app.js

// دالة لمعالجة طباعة المستند
function printDocument() {
    // تحديد المنطقة المحددة للطباعة باستخدام معرفها (ID)
    var printContents = document.getElementById('print-area').innerHTML;
    // تخزين المحتوى الأصلي لجسم المستند (body)
    var originalContents = document.body.innerHTML;

    // استبدال محتوى جسم المستند بمحتوى منطقة الطباعة فقط
    document.body.innerHTML = printContents;

    // تشغيل مربع حوار الطباعة الخاص بالمتصفح
    window.print();

    // استعادة المحتوى الأصلي لجسم المستند بعد الطباعة
    document.body.innerHTML = originalContents;
    // إعادة تحميل الصفحة لضمان استعادة جميع مكونات Blazor وحالاتها بشكل صحيح
    location.reload();
}

    //window.toggleDarkMode = function () {
    //    const body = document.body;
    //body.classList.toggle("dark-mode");
    //localStorage.setItem("darkMode", body.classList.contains("dark-mode"));
    //};

    //window.setInitialDarkMode = function () {
    //    if (localStorage.getItem("darkMode") === "true") {
    //    document.body.classList.add("dark-mode");
    //    }
    //};

