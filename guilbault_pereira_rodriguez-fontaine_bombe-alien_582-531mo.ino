#include <Arduino.h>
#include <MicroOscSlip.h>
#include <Bounce2.h>
#include <Chrono.h>
#include <M5_Encoder.h>

MicroOscSlip<128> monOsc(&Serial);
Bounce2::Button bouton1;
Bounce2::Button bouton2;
Bounce2::Button bouton3;
Chrono chronoPot;
M5_Encoder monEncodeur;

void setup()
{
    Serial.begin(115200);

    bouton1.attach(8, INPUT_PULLUP);
    bouton1.setPressedState(LOW);
    pinMode(9, OUTPUT);

    bouton2.attach(7, INPUT_PULLUP);
    bouton2.setPressedState(LOW);
    pinMode(6, OUTPUT);

    bouton3.attach(3, INPUT_PULLUP);
    bouton3.setPressedState(LOW);
    pinMode(2, OUTPUT);

    Wire.begin();
    monEncodeur.begin();
}

void loop()
{
    bouton1.update();
    bouton2.update();
    bouton3.update();
    monEncodeur.update();
    monOsc.onOscMessageReceived(traiterMessageOsc);

    if (bouton1.pressed())
    {
        monOsc.sendInt("/but1", 1);
    }
    
    if (bouton2.pressed())
    {
        monOsc.sendInt("/but2", 1);
    }
    
    if (bouton3.pressed())
    {
        monOsc.sendInt("/but3", 1);
    }
    if (chronoPot.hasPassed(20))
    {

        int valeurpot1 = analogRead(3);

        monOsc.sendInt("/pot1", valeurpot1);
        
        chronoPot.restart();

        int valeurpot2 = analogRead(0);

        monOsc.sendInt("/pot2", valeurpot2);
    }

    int changementEncodeur = monEncodeur.getEncoderChange();
    if (changementEncodeur != 0)
    {
        monOsc.sendInt("/enc/rot", changementEncodeur);
    }
}

void traiterMessageOsc(MicroOscMessage &message)
{
    if (message.checkOscAddressAndTypeTags("/lumiere", "i"))
    {
        int valeur = message.nextAsInt();
        digitalWrite(9, valeur);
    }
    if (message.checkOscAddressAndTypeTags("/lumiere2", "i"))
    {
        int valeur = message.nextAsInt();
        digitalWrite(6, valeur);
    }
    if (message.checkOscAddressAndTypeTags("/lumiere3", "i"))
    {
        int valeur = message.nextAsInt();
        digitalWrite(2, valeur);
    }
}
