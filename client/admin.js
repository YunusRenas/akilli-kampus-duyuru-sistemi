const logContainer = document.querySelector("#liveLogs");
const form = document.querySelector("#announcementForm");
let usersSeeded = false;

const sampleLogs = [
  "[SMS] Ahmet Öğretmen'e bildirim iletildi.",
  "[E-Posta] Ayşe Öğrenci'ye sınav duyurusu gönderildi.",
  "[Factory] NotificationFactory uygun kanalı üretti.",
  "[Observer] StudentObserver yeni duyurudan haberdar edildi.",
];

function addLogLine(text) {
  const row = document.createElement("div");
  row.className =
    "log-entry rounded-md border border-cyan-300/10 bg-white/6 px-3 py-2 text-slate-200";

  const time = new Date().toLocaleTimeString("tr-TR", {
    hour: "2-digit",
    minute: "2-digit",
    second: "2-digit",
  });

  row.innerHTML = `<span class="text-cyan-300">[${time}]</span> ${text}`;
  logContainer.prepend(row);

  while (logContainer.children.length > 5) {
    logContainer.lastElementChild.remove();
  }
}

async function seedUsers() {
  if (usersSeeded) {
    return;
  }

  const response = await fetch("/api/duyurular/ornek-kullanicilari-ekle", {
    method: "POST",
  });

  if (!response.ok) {
    throw new Error("Örnek kullanıcılar sisteme eklenemedi.");
  }

  usersSeeded = true;
  addLogLine("[Observer] Örnek öğrenci ve öğretmen sisteme abone edildi.");
}

sampleLogs.forEach((log, index) => {
  setTimeout(() => addLogLine(log), 700 + index * 900);
});

form.addEventListener("submit", async (event) => {
  event.preventDefault();

  const formData = new FormData(form);
  const title = formData.get("title");
  const content = formData.get("content");
  const type = Number(formData.get("type"));
  const dto = { type, title, content, audience: 1 };

  if (type === 1) {
    dto.courseCode = "GENEL";
    dto.examDateUtc = new Date(Date.now() + 7 * 86400000).toISOString();
  }

  if (type === 2) {
    dto.location = "Bakırçay Üniversitesi Kampüsü";
    dto.eventDateUtc = new Date(Date.now() + 7 * 86400000).toISOString();
  }

  if (type === 4) {
    dto.workingHours = "Hafta içi 08.30 - 22.00";
  }

  try {
    await seedUsers();
    addLogLine(`[Admin] "${title}" başlıklı duyuru API'ye gönderiliyor.`);

    const response = await fetch("/api/duyurular", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(dto),
    });

    if (!response.ok) {
      throw new Error("Duyuru yayınlanamadı.");
    }

    const labels = { 1: "Sınav", 2: "Etkinlik", 4: "Kütüphane" };
    addLogLine(`[Factory] ${labels[type]} duyurusu oluşturuldu.`);
    addLogLine("[Publisher] AnnouncementPublisher observer listesini bilgilendirdi.");
    addLogLine("[E-Posta] Kullanıcılara yeni duyuru gönderildi.");
    form.reset();
  } catch (error) {
    addLogLine(`[Hata] ${error.message}`);
  }
});

seedUsers().catch((error) => addLogLine(`[Hata] ${error.message}`));
