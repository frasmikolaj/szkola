# Sterowanie Silnikiem DC za pomocą Potencjometru (Arduino)

Projekt w języku C++ przeznaczony dla platformy Arduino, umożliwiający płynną regulację prędkości oraz kierunku obrotów silnika prądu stałego (DC) za pomocą potencjometru podłączonego do wejścia analogowego.

---

## 🛠 Wymagania sprzętowe

* Płytka Arduino (np. Uno, Nano, Mega)
* Sterownik silnika (np. L298N, L2D293D) lub tranzystor sterujący kierunkiem
* Silnik prądu stałego (DC)
* Potencjometr (podłączony do pinu `A0`)

### Przypisanie pinów (Pinout)

| Pin Arduino | Typ | Opis |
| --- | --- | --- |
| **`9`** (`silnikPWM`) | Wyjście PWM | Regulacja prędkości silnika (sygnał PWM 0–255) |
| **`8`** (`kierunek1`) | Wyjście cyfrowe | Sterowanie kierunkiem obrotów (stojan A) |
| **`7`** (`kierunek2`) | Wyjście cyfrowe | Sterowanie kierunkiem obrotów (stojan B) |
| **`A0`** | Wejście analogowe | Odczyt pozycji potencjometru |

---

## ⚙️ Działanie programu

1. **Odczyt analogowy:** Program pobiera wartość z potencjometru w zakresie `0`–`1023`.
2. **Skalowanie:** Odczyt jest przeliczany na zakres procentowy od `-100%` do `100%`.
3. **Martwa strefa (Dead zone):** Jeśli wartość bezwzględna procentów jest mniejsza niż `3%`, silnik zostaje całkowicie zatrzymany, co zapobiega drganiom wokół pozycji neutralnej.
4. **Przeliczenie na PWM:** Wartość procentowa jest konwertowana na sygnał PWM z zakresu `0`–`255` sterujący mocą silnika.
5. **Sterowanie kierunkiem:**
* Wartość dodatrzmiała (`> 0%`): Ruch do przodu.
* Wartość ujemna (`< 0%`): Ruch do tyłu.
* Zero (`0%`): Stop.


6. **Monitor szeregowy:** Aktualny stan (procent mocy i wartość PWM) jest wypisywany w Monitorze Portu Szeregowego z prędkością **9600 baud**.

---

## 🚀 Uruchomienie

1. Podłącz układ zgodnie z powyższą tabelą pinów.
2. Otwórz środowisko **Arduino IDE**.
3. Wklej kod do nowego szkicu i wybierz odpowiednią płytkę oraz port.
4. Wgraj program (`Upload`) do mikrokontrolera.
5. Otwórz **Monitor Portu Szeregowego** (`Ctrl + Shift + M`), aby obserwować parametry pracy silnika.
