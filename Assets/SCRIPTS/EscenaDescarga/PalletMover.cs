using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PalletMover : ManejoPallets {

    public MoveType miInput;
    public enum MoveType {
        WASD,
        Arrows
    }

    public ManejoPallets Desde, Hasta;
    bool segundoCompleto = false;

    private float minSwipeDistance = 50f;
    private Vector2 _startTouchPos;
    private bool _isSwiping = false;
    private int _activeFingerId = -1;

    private void Update() {
        switch (miInput) {
            case MoveType.WASD:
                if (!Tenencia() && Desde.Tenencia() && Input.GetKeyDown(KeyCode.A)) {
                    PrimerPaso();
                }
                if (Tenencia() && Input.GetKeyDown(KeyCode.S)) {
                    SegundoPaso();
                }
                if (segundoCompleto && Tenencia() && Input.GetKeyDown(KeyCode.D)) {
                    TercerPaso();
                }
                break;
            case MoveType.Arrows:
                if (!Tenencia() && Desde.Tenencia() && Input.GetKeyDown(KeyCode.LeftArrow)) {
                    PrimerPaso();
                }
                if (Tenencia() && Input.GetKeyDown(KeyCode.DownArrow)) {
                    SegundoPaso();
                }
                if (segundoCompleto && Tenencia() && Input.GetKeyDown(KeyCode.RightArrow)) {
                    TercerPaso();
                }
                break;
            default:
                break;
        }
        DetectSlide();
    }
    private void DetectSlide()
    {
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);

                if (t.phase == TouchPhase.Began && !_isSwiping && EsMiMitadDePantalla(t.position.x))
                {
                    _startTouchPos = t.position;
                    _activeFingerId = t.fingerId;
                    _isSwiping = true;
                }
                else if (_isSwiping && t.fingerId == _activeFingerId)
                {
                    if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Ended)
                    {
                        if (EvaluarGesto(t.position - _startTouchPos))
                        {
                            _isSwiping = false;
                            _activeFingerId = -1;
                        }
                    }
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    {
                        _isSwiping = false;
                        _activeFingerId = -1;
                    }
                }
            }
        }
    }

    private bool EsMiMitadDePantalla(float posX)
    {
        if (!DatosPartida.isMultiplayer) return true;

        float mitad = Screen.width * 0.5f;
        return (miInput == MoveType.WASD) ? (posX < mitad) : (posX >= mitad);
    }

    private bool EvaluarGesto(Vector2 delta)
    {
        if (delta.magnitude < minSwipeDistance) return false;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            if (delta.x < 0 && !Tenencia() && Desde.Tenencia())
            {
                PrimerPaso();
                return true;
            }
            else if (delta.x > 0 && segundoCompleto && Tenencia())
            {
                TercerPaso();
                return true;
            }
        }
        else
        {
            if (delta.y < 0 && Tenencia() && !segundoCompleto)
            {
                SegundoPaso();
                return true;
            }
        }

        return false;
    }


    void PrimerPaso() {
        Desde.Dar(this);
        segundoCompleto = false;
    }
    void SegundoPaso() {
        base.Pallets[0].transform.position = transform.position;
        segundoCompleto = true;
    }
    void TercerPaso() {
        Dar(Hasta);
        segundoCompleto = false;
    }

    public override void Dar(ManejoPallets receptor) {
        if (Tenencia()) {
            if (receptor.Recibir(Pallets[0])) {
                Pallets.RemoveAt(0);
            }
        }
    }
    public override bool Recibir(Pallet pallet) {
        if (!Tenencia()) {
            pallet.Portador = this.gameObject;
            base.Recibir(pallet);
            return true;
        }
        else
            return false;
    }
}
