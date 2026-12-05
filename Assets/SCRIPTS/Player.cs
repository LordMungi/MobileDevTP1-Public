using System;
using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public event Action<int> OnMoneyChanged;
    public event Action<int> OnBagsChanged;
    public event Action<Estados> OnStateChanged;
    public event Action<ControladorDeDescarga> OnContrDescAssigned;

    private int _dinero = 0;
    public int Dinero
    {
        get => _dinero;
        set
        {
            if (_dinero != value)
            {
                _dinero = value;
                OnMoneyChanged?.Invoke(_dinero);
            }
        }
    }
    public int IdPlayer = 0;

    public Bolsa[] Bolasas;
    int CantBolsAct = 0;
    public string TagBolsas = "";

    public enum Estados { EnDescarga, EnConduccion, EnCalibracion, EnTutorial }
    public Estados EstAct = Estados.EnConduccion;

    public bool EnConduccion = true;
    public bool EnDescarga = false;

    public ControladorDeDescarga ContrDesc;
    public ContrCalibracion ContrCalib;
    public ContrTutorial ContrTuto;

    Visualizacion MiVisualizacion;

    //------------------------------------------------------------------//

    // Use this for initialization
    void Start()
    {
        for (int i = 0; i < Bolasas.Length; i++)
            Bolasas[i] = null;

        MiVisualizacion = GetComponent<Visualizacion>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    //------------------------------------------------------------------//

    public bool AgregarBolsa(Bolsa b)
    {
        if (CantBolsAct + 1 <= Bolasas.Length)
        {
            Bolasas[CantBolsAct] = b;
            CantBolsAct++;
            Dinero += (int)b.Monto;
            b.Desaparecer();
            OnBagsChanged?.Invoke(CantBolsAct);
            return true;
        }
        else
        {
            return false;
        }
    }

    public void VaciarInv()
    {
        for (int i = 0; i < Bolasas.Length; i++)
            Bolasas[i] = null;

        CantBolsAct = 0;
        OnBagsChanged?.Invoke(CantBolsAct);
    }

    public bool ConBolasas()
    {
        for (int i = 0; i < Bolasas.Length; i++)
        {
            if (Bolasas[i] != null)
            {
                return true;
            }
        }
        return false;
    }

    public void SetContrDesc(ControladorDeDescarga contr)
    {
        ContrDesc = contr;
        OnContrDescAssigned?.Invoke(ContrDesc);
    }

    public ControladorDeDescarga GetContr()
    {
        return ContrDesc;
    }

    public void CambiarACalibracion()
    {
        MiVisualizacion.CambiarACalibracion();
        EstAct = Player.Estados.EnCalibracion;
        OnStateChanged?.Invoke(EstAct);
    }

    public void CambiarATutorial()
    {
        MiVisualizacion.CambiarATutorial();
        EstAct = Player.Estados.EnTutorial;
        ContrTuto.Iniciar();
        OnStateChanged?.Invoke(EstAct);
    }

    public void CambiarAConduccion()
    {
        MiVisualizacion.CambiarAConduccion();
        EstAct = Player.Estados.EnConduccion;
        OnStateChanged?.Invoke(EstAct);
    }

    public void CambiarADescarga()
    {
        MiVisualizacion.CambiarADescarga();
        EstAct = Player.Estados.EnDescarga;
        OnStateChanged?.Invoke(EstAct);
    }

public void SacarBolasa()
    {
        for (int i = 0; i < Bolasas.Length; i++)
        {
            if (Bolasas[i] != null)
            {
                Bolasas[i] = null;
                CantBolsAct = Mathf.Max(0, CantBolsAct - 1);
                OnBagsChanged?.Invoke(CantBolsAct);
                return;
            }
        }
    }


}
