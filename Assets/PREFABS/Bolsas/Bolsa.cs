using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Bolsa : MonoBehaviour, IResettable
{
	public Pallet.Valores Monto;
	//public int IdPlayer = 0;
	public string TagPlayer = "";
	public Texture2D ImagenInventario;
	Player Pj = null;
	
	bool Desapareciendo;
	public GameObject Particulas;
	public float TiempParts = 2.5f;
    private float _tiempPartsOrig;

    public Action<Bolsa> OnCollection;
    // Use this for initialization
    private void Awake()
    {
        _tiempPartsOrig = TiempParts;
    }

    public void Assign(params object[] parameters)
    {
        if (parameters.Length >= 2)
        {
            transform.SetPositionAndRotation((Vector3)parameters[0], (Quaternion)parameters[1]);
        }
        Desapareciendo = false;
        TiempParts = _tiempPartsOrig;
        GetComponent<Renderer>().enabled = true;
        GetComponent<Collider>().enabled = true;
        if (Particulas != null)
            Particulas.SetActive(false);

        gameObject.SetActive(true);
    }

    public void Reset()
    {
        Desapareciendo = false;
        TiempParts = _tiempPartsOrig;
        Pj = null;
		OnCollection = null;
        if (Particulas != null)
        {
            Particulas.GetComponent<ParticleSystem>().Stop();
            Particulas.SetActive(false);
        }
        gameObject.SetActive(false);
    }

    void Start () 
	{
		Monto = Pallet.Valores.Valor2;
		
		
		if(Particulas != null)
			Particulas.SetActive(false);
			
	}
	
	// Update is called once per frame
	void Update ()
	{
		if(Desapareciendo)
		{
			TiempParts -= Time.deltaTime;
			if(TiempParts <= 0)
			{
				GetComponent<Renderer>().enabled = true;
				GetComponent<Collider>().enabled = true;
				
				Particulas.GetComponent<ParticleSystem>().Stop();

				if (OnCollection != null)
					OnCollection.Invoke(this);
				else
					gameObject.SetActive(false);
			}
		}
		
	}
	
	void OnTriggerEnter(Collider coll)
	{
		if(coll.tag == TagPlayer)
		{
			Pj = coll.GetComponent<Player>();
			//if(IdPlayer == Pj.IdPlayer)
			//{
				if(Pj.AgregarBolsa(this))
					Desaparecer();
			//}
		}
	}
	
	public void Desaparecer()
	{
		if (Particulas != null)
			Particulas.SetActive(true);

		Particulas.GetComponent<ParticleSystem>().Play();
		Desapareciendo = true;
		
		GetComponent<Renderer>().enabled = false;
		GetComponent<Collider>().enabled = false;
		
		if(Particulas != null)
		{
			Particulas.GetComponent<ParticleSystem>().Play();
		}
	
	}
}
