const recognitionForm = document.getElementById("recognitionForm");
const audioFileInput = document.getElementById("audioFile");
const recognizeButton = document.getElementById("recognizeButton");

const recognitionResult = document.getElementById("recognitionResult");
const resultSongInfo = document.getElementById("resultSongInfo");
const resultTitle = document.getElementById("resultTitle");
const resultArtist = document.getElementById("resultArtist");
const resultAlbum = document.getElementById("resultAlbum");
const resultMessage = document.getElementById("resultMessage");

const songDetailsLink = document.getElementById("songDetailsLink");

recognitionForm.addEventListener("submit", async function (event) {
  // Sayfanın yeniden yüklenmesini engelle
  event.preventDefault();

  const audioFile = audioFileInput.files[0];

  await recognizeAudio(audioFile);
});

async function recognizeAudio(audioFile) {
  // Önceki tanıma sonucunu gizle
  recognitionResult.classList.add("d-none");
  resultSongInfo.classList.add("d-none");

  songDetailsLink.classList.add("d-none");
  songDetailsLink.removeAttribute("href");

  // Dosya kontrolü
  if (!audioFile) {
    alert("Lütfen bir ses dosyası seçin.");
    return;
  }

  // Dosya boyutu kontrolü
  if (audioFile.size > 10 * 1024 * 1024) {
    alert("Ses dosyası 10 MB sınırını aşamaz.");
    return;
  }

  // Ses dosyasını gönderime hazırla
  const formData = new FormData();
  formData.append("audioFile", audioFile);

  // İşlem sırasında butonu devre dışı bırak
  recognizeButton.disabled = true;
  startRecordingButton.disabled = true;
  recognizeButton.textContent = "Müzik tanınıyor...";

  try {
    // Backend'e POST isteği gönder
    const response = await fetch("/api/recognition/identify", {
      method: "POST",
      body: formData,
    });

    // İstek sınırı kontrolü
    if (response.status === 429) {
      alert("Çok fazla istek gönderdiniz. Bir dakika sonra tekrar deneyin.");
      return;
    }

    // API yanıtını JSON formatında al
    const result = await response.json();

    console.log("Müzik tanıma sonucu:", result);

    if (!response.ok || !result.success) {
      alert(result.message || "Müzik tanıma işlemi başarısız.");
      return;
    }

    // Sonuç kartını görünür hale getir
    recognitionResult.classList.remove("d-none");

    // API'den gelen mesajı göster
    resultMessage.textContent = result.message;

    // Şarkı tanındıysa bilgilerini göster
    if (result.isRecognized) {
      resultSongInfo.classList.remove("d-none");

      resultTitle.textContent = result.title || "Bilinmeyen Şarkı";
      resultArtist.textContent = result.artist || "Bilinmeyen Sanatçı";
      resultAlbum.textContent = result.album || "Albüm bilgisi yok";

      // Veritabanı eşleşmesini kontrol et
      if (result.hasDatabaseMatch) {
        resultMessage.className = "alert alert-success mb-0";

        // Eşleşen şarkının detay sayfasına bağlantı oluştur
        songDetailsLink.href = `/Songs/Details/${result.matchedSongId}`;

        // Detay butonunu görünür hale getir
        songDetailsLink.classList.remove("d-none");
      } else {
        resultMessage.className = "alert alert-warning mb-0";
      }
    } else {
      // Şarkı tanınamadı
      resultSongInfo.classList.add("d-none");
      resultMessage.className = "alert alert-warning mb-0";
    }
  } catch (error) {
    console.error("Müzik tanıma hatası:", error);
    alert("İşlem sırasında bir hata oluştu.");
  } finally {
    // Butonları tekrar kullanılabilir hale getir
    recognizeButton.disabled = false;
    startRecordingButton.disabled = false;
    recognizeButton.textContent = "Müziği Tanı";
  }
}

const startRecordingButton = document.getElementById("startRecordingButton");

const stopRecordingButton = document.getElementById("stopRecordingButton");

const recordingStatus = document.getElementById("recordingStatus");

let mediaRecorder;
let audioChunks = [];
let recordingTimer;

// Ses kaydını başlat
startRecordingButton.addEventListener("click", async function () {
  startRecordingButton.disabled = true;
  recognizeButton.disabled = true;

  let stream;

  try {
    // Mikrofon izni iste
    stream = await navigator.mediaDevices.getUserMedia({
      audio: true,
    });

    // Ses kayıt nesnesini oluştur
    mediaRecorder = new MediaRecorder(stream);
    audioChunks = [];

    // Kaydedilen ses parçalarını topla
    mediaRecorder.ondataavailable = function (event) {
      if (event.data.size > 0) {
        audioChunks.push(event.data);
      }
    };

    // Kayıt tamamlandığında çalışır
    mediaRecorder.onstop = async function () {
      clearTimeout(recordingTimer);

      stopRecordingButton.disabled = true;

      // Mikrofonu kapat
      stream.getTracks().forEach((track) => track.stop());

      const mimeType = mediaRecorder.mimeType;

      const extension = mimeType.includes("mp4")
        ? "mp4"
        : mimeType.includes("ogg")
          ? "ogg"
          : "webm";

      // Ses parçalarını tek dosyaya dönüştür
      const audioBlob = new Blob(audioChunks, {
        type: mimeType,
      });

      const audioFile = new File([audioBlob], `recording.${extension}`, {
        type: mimeType,
      });

      recordingStatus.textContent = "Kayıt tamamlandı. Müzik tanınıyor...";

      try {
        // Ortak API fonksiyonunu kullan
        await recognizeAudio(audioFile);

        recordingStatus.textContent = "Tanıma işlemi tamamlandı.";
      } finally {
        startRecordingButton.disabled = false;
        recognizeButton.disabled = false;
      }
    };

    mediaRecorder.start();

    stopRecordingButton.disabled = false;

    recordingStatus.textContent = "Ses kaydediliyor...";

    // 10 saniye sonra kaydı otomatik durdur
    recordingTimer = setTimeout(function () {
      if (mediaRecorder.state === "recording") {
        mediaRecorder.stop();
      }
    }, 10000);
  } catch (error) {
    stream?.getTracks().forEach((track) => track.stop());

    startRecordingButton.disabled = false;
    recognizeButton.disabled = false;
    stopRecordingButton.disabled = true;

    console.error("Mikrofon hatası:", error);

    recordingStatus.textContent =
      "Mikrofona erişilemedi veya kayıt başlatılamadı.";
  }
});

// Ses kaydını manuel olarak durdur
stopRecordingButton.addEventListener("click", function () {
  if (mediaRecorder && mediaRecorder.state === "recording") {
    mediaRecorder.stop();
  }
});
