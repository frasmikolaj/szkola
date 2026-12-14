
#include <Wire.h>
#include <LiquidCrystal_I2C.h>

LiquidCrystal_I2C lcd(0x27, 16, 2);

int silnikPWM = 9;
int kierunek1 = 8;
int kierunek2 = 7;

void setup() {
  Serial.begin(9600);

  pinMode(silnikPWM, OUTPUT);
  pinMode(kierunek1, OUTPUT);
  pinMode(kierunek2, OUTPUT);

  lcd.init();
  lcd.backlight();

  lcd.setCursor(0, 0);
  lcd.print("Sterowanie:");
}

void loop() {
  int odczyt = analogRead(A0);

  // Zakres od -100 do 100
  int procent = map(odczyt, 0, 1023, 100, -100);

  // Martwa strefa na srodku
  if (abs(procent) < 3) {
    procent = 0;
  }

  // Przeliczenie na PWM 0-255
  int pwm = map(abs(procent), 0, 100, 0, 255);

  if (procent < 0) {
    digitalWrite(kierunek1, HIGH);
    digitalWrite(kierunek2, LOW);
  }
  else if (procent > 0) {
    digitalWrite(kierunek1, LOW);
    digitalWrite(kierunek2, HIGH);
  }
  else {
    digitalWrite(kierunek1, LOW);
    digitalWrite(kierunek2, LOW);
  }

  analogWrite(silnikPWM, pwm);

  // Wyswietlanie wartosci na LCD
  lcd.setCursor(0, 1);
  lcd.print("Wartosc: ");
  lcd.print(procent);
  lcd.print("%   ");

  // Monitor portu szeregowego
  Serial.print("Sterowanie: ");
  Serial.print(procent);
  Serial.print("% | PWM: ");
  Serial.println(pwm);

  delay(50);
}
