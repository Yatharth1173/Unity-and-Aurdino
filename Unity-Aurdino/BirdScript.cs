using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO.Ports;
using System.Threading;


public class BirdScript : MonoBehaviour
{

    
    


//dd===============================================
    public Rigidbody2D rbody;
    public float flapStrength;
    public LogicScript logic;
    public bool birdIsAlive = true;
    public AudioSource flyAudio;
    private SerialPort serial;
    private string buffer = "";

    bool wasTouched = false;

    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();



        //lll/
        string portName = "/dev/cu.usbmodem9C139EEC7B4C2";

        serial = new SerialPort(portName, 9600);
        serial.Parity = Parity.None;
        serial.DataBits = 8;
        serial.StopBits = StopBits.One;
        serial.Handshake = Handshake.None;
        serial.ReadTimeout = 1;
        serial.DtrEnable = true;
        serial.RtsEnable = true;

        try
        {
            serial.Open();
            Invoke("FlushSerial", 2f);
            Debug.Log("Serial port opened: " + portName);



            

            //Thread.Sleep(3000);
            Debug.Log("Bytes available after wait: " + serial.BytesToRead);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Could not open serial port: " + e.Message);
        }

    }

    public void FlushSerial()
    {
        if (serial != null && serial.IsOpen)
        {
            serial.DiscardInBuffer();
            Debug.Log("Serial buffer cleared");
        }
    }

    // Update is called once per frame
    void Update()
    {

        if (serial != null && serial.IsOpen)
        {
            try
            {
                while (serial.BytesToRead > 0)
                {
                    char c = (char)serial.ReadChar();

                    if (c == '1')
                    {
                        if (!wasTouched && birdIsAlive)
                        {
                            Flap();
                        }
                        wasTouched = true;
                    }
                    else if (c == '0')
                    {
                        wasTouched = false;
                    }
                }
            }
            catch (System.Exception) { }
        }

        // keyboard fallback
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && birdIsAlive)
        {
            Flap();
        }

    }

    void Flap()
    {
        playJumpAudio();
        rbody.velocity = Vector2.up * flapStrength;
    }

    void OnBecameInvisible()
    {
        birdIsAlive = false;
        logic.gameOver();
        Destroy(gameObject);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer != 6) {
            birdIsAlive = false;
            logic.gameOver();

        }
    }

    private void playJumpAudio() {
        flyAudio.Play();
    }

    void OnApplicationQuit()
    {
        if (serial != null && serial.IsOpen)
        {
            serial.Close();
            Debug.Log("Serial port closed");
        }
    }
}
