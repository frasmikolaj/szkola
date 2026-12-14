# Sterowanie silnikiem DC za pomocą Arduino UNO

Projekt przedstawia układ sterowania silnikiem prądu stałego (DC) za pomocą mikrokontrolera Arduino UNO, potencjometru oraz sterownika silnika L293D (mostek H). Układ umożliwia płynną regulację prędkości oraz zmianę kierunku obrotów silnika, a aktualna wartość sterowania prezentowana jest na wyświetlaczu LCD 16x2 z interfejsem I2C. Dodatkowo w symulacji wykorzystano wirtualny oscyloskop w środowisku **Tinkercad Circuits** do obserwacji sygnału PWM.

---

## 🛠️ 1. Wykorzystane elementy

* **Arduino UNO** (lub zgodny mikrokontroler)
* **Silnik prądu stałego (DC)**
* **Sterownik silnika L293D** (mostek H)
* **Potencjometr** (10 kΩ)
* **Wyświetlacz LCD 16x2** z modułem I2C
* **Bateria 9 V** (zasilanie silnika)
* **Przewody połączeniowe**
* **Oscyloskop** (narzędzie w Tinkercad Circuits)

---

## ⚙️ 2. Zasada działania

Potencjometr podłączony do wejścia analogowego `A0` dostarcza surową wartość z zakresu `0–1023`. W programie wartość ta jest przeliczana na zakres procentowy od `-100` do `100`:

* **Wartości dodatnie:** obrót silnika w jednym kierunku.
* **Wartości ujemne:** obrót silnika w przeciwnym kierunku.
* **Wartość 0:** zatrzymanie silnika.

> 💡 **Martwa strefa:** W programie zaimplementowano martwą strefę wokół wartości zerowej, co zapobiega przypadkowemu drganiu lub uruchamianiu silnika, gdy potencjometr znajduje się w pozycji środkowej.

---

## 🔌 3. Przypisanie pinów Arduino

| Pin Arduino | Podłączony element / Funkcja |
| --- | --- |
| **A0** | Potencjometr (wejście analogowe) |
| **D9** | PWM – regulacja prędkości silnika (Enable L293D) |
| **D8** | Kierunek obrotów – sterowanie IN1 |
| **D7** | Kierunek obrotów – sterowanie IN2 |
| **A4 (SDA)** | Wyświetlacz LCD – linia SDA (I2C) |
| **A5 (SCL)** | Wyświetlacz LCD – linia SCL (I2C) |

---

## 📱 4. Wyświetlacz LCD

Do prezentowania stanu układu wykorzystano ekran LCD 16x2 sterowany po magistrali I2C. Wyświetla on aktualne sterowanie w zakresie od **-100%** do **+100%**:

* `-100%` – maksymalna prędkość w pierwszym kierunku,
* `0%` – silnik zatrzymany,
* `+100%` – maksymalna prędkość w przeciwnym kierunku.

---

## ⚡ 5. Regulacja prędkości silnika (PWM)

Regulacja prędkości bazuje na modulacji szerokości impulsu (**PWM**):

* Wartość PWM jest wyznaczana jako wartość bezwzględna z procentowego wychylenia potencjometru i skalowana do zakresu `0–255`.
* Zmiana położenia suwaka potencjometru modyfikuje współczynnik wypełnienia sygnału PWM, bezpośrednio wpływając na prędkość obrotową silnika.

---

## 📈 6. Obserwacja sygnału za pomocą oscyloskopu

W środowisku Tinkercad Circuits podłączono oscyloskop do pinu **D9** w celu analizy generowanego przebiegu PWM. Umożliwia to:

* Wizualizację kształtu fali prostokątnej PWM.
* Obserwację dynamicznych zmian współczynnika wypełnienia (duty cycle).
* Analizę sygnału przy skrajnych i pośrednich pozycjach potencjometru.

---

## 💻 7. Zastosowane funkcje Arduino

W kodzie projektu wykorzystano m.in. następujące wbudowane funkcje:

* `pinMode()` / `digitalWrite()` / `digitalRead()` – obsługa pinów cyfrowych,
* `analogRead()` – odczyt pozycji potencjometru,
* `map()` / `constrain()` – przeliczanie i skalowanie zakresu wartości,
* `analogWrite()` – generowanie sygnału PWM na pinie 9,
* `abs()` – wyznaczanie wartości bezwzględnej,
* `lcd.print()` – wypisywanie komunikatów na ekranie LCD,
* `Serial.print()` – przesyłanie danych diagnostycznych do Monitora Portu Szeregowego.

---

## 🚀 8. Możliwości rozwoju projektu

Projekt można w przyszłości rozbudować o:

* **Czujnik Halla / Enkoder:** do precyzyjnego pomiaru rzeczywistej prędkości obrotowej (RPM).
* **Regulator PID:** dla automatycznego utrzymywania stałej prędkości pod obciążeniem.
* **Rozbudowane menu LCD:** wyświetlanie dodatkowych parametrów (np. kierunek tekstem, stan zasilania).

---

## 🎓 9. Środowisko realizacji

* **Platforma:** Tinkercad Circuits
* **Cel projektu:** Nauka podstaw elektroniki, sterowania silnikami DC za pomocą mostka H (L293D), obsługi sygnałów PWM, interfacowania wyświetlaczy LCD I2C oraz praktycznego wykorzystania wirtualnych przyrządów pomiarowych.
