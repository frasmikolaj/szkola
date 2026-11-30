# Sterowanie silnikiem za pomocą Arduino i klawiatury 4x4

## Opis projektu

Projekt przedstawia system sterowania silnikiem za pomocą mikrokontrolera Arduino, klawiatury matrycowej 4x4 oraz wyświetlacza LCD 16x2.

Użytkownik może uruchomić urządzenie, wybrać jeden z dwóch dostępnych programów pracy silnika oraz obserwować aktualny stan urządzenia na wyświetlaczu LCD.

Program wykorzystuje automat stanów, dzięki któremu sterowanie urządzeniem odbywa się w sposób uporządkowany.

## Wykorzystane komponenty

- Arduino (np. Arduino Uno)
- Wyświetlacz LCD 16x2 z biblioteką Adafruit\_LiquidCrystal
- Klawiatura matrycowa 4x4
- Silnik elektryczny
- Układ sterujący silnikiem (np. tranzystor lub moduł przekaźnika)
- Przewody połączeniowe

## Biblioteki

W projekcie wykorzystano następujące biblioteki:

- `Adafruit_LiquidCrystal.h` – obsługa wyświetlacza LCD.
- `Keypad.h` – obsługa klawiatury matrycowej 4x4.

## Podłączenie elementów

### Klawiatura 4x4

| Element | Pin Arduino |
| --- | --- |
| Wiersz 1 | 2 |
| Wiersz 2 | 3 |
| Wiersz 3 | 4 |
| Wiersz 4 | 5 |
| Kolumna 1 | 6 |
| Kolumna 2 | 7 |
| Kolumna 3 | 8 |
| Kolumna 4 | 9 |

### Silnik

| Element | Pin Arduino |
| --- | --- |
| Sterowanie silnikiem | 10 |

Silnik jest sterowany za pomocą sygnału cyfrowego:

- `HIGH` – silnik włączony.
- `LOW` – silnik wyłączony.

**Uwaga:** Silnika nie należy podłączać bezpośrednio do pinu Arduino. Należy zastosować odpowiedni układ sterujący.

### Wyświetlacz LCD

Wyświetlacz LCD 16x2 jest obsługiwany przez bibliotekę `Adafruit_LiquidCrystal`.

## Zasada działania programu

Po uruchomieniu Arduino urządzenie znajduje się w stanie wyłączonym.

Na wyświetlaczu pojawia się komunikat:

text

```text
Wylaczone
0 = Wlacz
```

Po naciśnięciu klawisza `0` urządzenie przechodzi do stanu gotowości. Wyświetlacz pokazuje dostępne programy:

text

```text
Wybierz program
1=Std 2=Bawelna
```

Użytkownik może wybrać jeden z dwóch programów:

### Program STANDARD

- Uruchamiany klawiszem `1`.
- Silnik zostaje włączony.
- Czas działania wynosi 5 sekund.
- Po upływie czasu silnik zostaje wyłączony.
- Na wyświetlaczu pojawia się komunikat `Koniec STANDARD`.

### Program BAWELNA

- Uruchamiany klawiszem `2`.
- Silnik zostaje włączony.
- Czas działania wynosi 3,5 sekundy.
- Po upływie czasu silnik zostaje wyłączony.
- Na wyświetlaczu pojawia się komunikat `Koniec BAWELNA`.

Po zakończeniu programu urządzenie odczekuje 1,5 sekundy, a następnie wraca do stanu wyłączonego.

## Obsługa klawiatury

| Klawisz | Funkcja |
| --- | --- |
| `0` | Włączenie urządzenia |
| `0` | Wyłączenie urządzenia w stanie gotowości |
| `*` | Wyłączenie urządzenia w stanie gotowości |
| `1` | Uruchomienie programu STANDARD |
| `2` | Uruchomienie programu BAWELNA |

Pozostałe klawisze nie mają przypisanych funkcji.

## Stany programu

Program wykorzystuje cztery podstawowe stany:

| Stan | Wartość | Opis |
| --- | --- | --- |
| WYLACZONA | 0 | Urządzenie jest wyłączone |
| WLACZONY | 1 | Urządzenie oczekuje na wybór programu |
| STANDARD | 2 | Wykonywanie programu STANDARD |
| BAWELNA | 3 | Wykonywanie programu BAWELNA |

## Pomiar czasu

Do odmierzania czasu pracy silnika wykorzystano funkcję `millis()`.

Dzięki temu czas działania programów jest kontrolowany bez konieczności ciągłego zatrzymywania wykonywania programu za pomocą funkcji `delay()`.

Wyjątkiem jest krótka pauza po zakończeniu programu, wynosząca 1500 ms.

## Uruchomienie projektu

1. Podłącz wszystkie komponenty zgodnie z tabelami połączeń.
2. Zainstaluj wymagane biblioteki w Arduino IDE.
3. Otwórz plik z kodem programu.
4. Wybierz odpowiednią płytkę Arduino i port komunikacyjny.
5. Wgraj program do mikrokontrolera.
6. Po uruchomieniu urządzenia korzystaj z klawiatury 4x4, aby wybierać dostępne funkcje.

## Podsumowanie

Projekt umożliwia sterowanie silnikiem za pomocą klawiatury matrycowej 4x4 i wyświetlacza LCD 16x2.

Zastosowanie automatu stanów pozwala na łatwe zarządzanie pracą urządzenia, a wykorzystanie funkcji `millis()` umożliwia precyzyjne odmierzanie czasu działania wybranych programów.

Projekt może stanowić podstawę do dalszej rozbudowy, np. o kolejne programy pracy, regulację czasu działania silnika lub dodatkowe funkcje sterowania.
