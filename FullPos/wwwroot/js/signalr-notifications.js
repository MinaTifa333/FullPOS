// wwwroot/js/orderNotifications.js

let connection = null;

export async function startConnection(dotNetHelper) {
    // تحميل مكتبة SignalR ديناميكيًا من CDN موثوق (cdnjs - أحدث إصدار متوفر حاليًا 9.0.6، لكن يمكن تحديثه)
    if (window.signalR) {
        initializeConnection(dotNetHelper);
        return;
    }

    const script = document.createElement("script");
    script.src = "https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/9.0.6/signalr.min.js";
    // إذا أردت أحدث إصدار تلقائيًا، استخدم jsDelivr:
    // script.src = "https://cdn.jsdelivr.net/npm/@microsoft/signalr@latest/dist/browser/signalr.min.js";

    script.onload = () => {
        if (window.signalR) {
            initializeConnection(dotNetHelper);
        } else {
            console.error("فشل تحميل مكتبة SignalR");
        }
    };

    script.onerror = () => {
        console.error("خطأ في تحميل مكتبة SignalR من الـ CDN");
    };

    document.body.appendChild(script);
}

function initializeConnection(dotNetHelper) {
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/orderNotification")
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Information)
        .build();

    // استقبال الإشعار من السيرفر
    connection.on("ReceiveOrderNotification", (data) => {
        console.log("طلب جديد وصل:", data);
        // إرسال الرسالة إلى C# (الدالة OnNewOrderNotification)
        dotNetHelper.invokeMethodAsync("OnNewOrderNotification", data.Message || data.message || "طلب جديد!");
    });

    connection.start()
        .then(() => console.log("تم الاتصال بـ SignalR بنجاح"))
        .catch(err => console.error("فشل بدء الاتصال بـ SignalR:", err));
}

export async function stopConnection() {
    if (connection) {
        await connection.stop();
        console.log("تم إيقاف اتصال SignalR");
    }
}