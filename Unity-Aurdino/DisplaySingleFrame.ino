#include "Arduino_LED_Matrix.h"

ArduinoLEDMatrix matrix;
const int touchPin = 2;
bool lastState = false;

const uint32_t smile[] = {
  0x0, 0x0, 0x660066, 0x0,
  0x0, 0x0, 0x3c003c, 0x0
};

void setup() {
  matrix.begin();
  pinMode(touchPin, INPUT_PULLUP);
  Serial.begin(9600);
  delay(2000);
  Serial.println("READY");
}

void loop() {

  bool isTouched = (digitalRead(touchPin) == LOW);

  if (isTouched != lastState) {
    if (isTouched) {
      Serial.println("1");   // faster than strings
    } else {
      Serial.println("0");
    }
    lastState = isTouched;
  }
  
}
