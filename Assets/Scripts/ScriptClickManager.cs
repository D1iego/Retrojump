using UnityEngine;

using System.Collections;



[RequireComponent(typeof(Collider2D))] // Asegura que haya un collider

public class ScriptClickManager : MonoBehaviour

{

    [Header("Referencias de Objetos")]

    [Tooltip("Arrastra aquí el objeto padre que contiene las 3 imágenes superiores (GrupoMenuSuperior).")]

    [SerializeField] private GameObject grupoSuperior;

   

    [Tooltip("Arrastra aquí el cuadro de texto café (CuadroTextoFondo).")]

    [SerializeField] private GameObject cuadroTexto;



    [Header("Configuración de Animación")]

    [SerializeField] private float velocidadAnimacion = 0.5f; // Segundos que tarda la animación

    [SerializeField] private float distanciaMovimientoVertical = 10f; // Qué tanto bajan/suben



    private Vector3 posOriginalGrupoSuperior;

    private Vector3 posOriginalCuadro;

    private Coroutine corrutinaAnimacion;



    void Start()

    {

        // Guardar las posiciones originales al inicio

        if (grupoSuperior != null) posOriginalGrupoSuperior = grupoSuperior.transform.position;

        if (cuadroTexto != null) posOriginalCuadro = cuadroTexto.transform.position;

    }



    // Unity llama a esta función automáticamente cuando haces clic en el BoxCollider2D de este objeto

    private void OnMouseDown()

    {

        InvertirMenu();

    }



    public void InvertirMenu()

    {

        if (grupoSuperior == null || cuadroTexto == null)

        {

            Debug.LogError("Faltan referencias de objetos en el script ScriptClickManager.");

            return;

        }



        // Detener la animación si ya se estaba ejecutando

        if (corrutinaAnimacion != null) StopCoroutine(corrutinaAnimacion);



        Vector3 botones = posOriginalGrupoSuperior + Vector3.down * distanciaMovimientoVertical;
        Vector3 panel = posOriginalCuadro + Vector3.up * distanciaMovimientoVertical;
        corrutinaAnimacion = StartCoroutine(AnimarMovimiento(botones, panel));
    }

    private IEnumerator AnimarMovimiento(Vector3 destGrupo, Vector3 destCuadro)

    {

        float tiempo = 0;

        Vector3 inicioGrupo = grupoSuperior.transform.position;

        Vector3 inicioCuadro = cuadroTexto.transform.position;



        while (tiempo < 1f)

        {

            tiempo += Time.deltaTime / velocidadAnimacion;

           

            // Usamos Lerp para un movimiento suave frame a frame

            grupoSuperior.transform.position = Vector3.Lerp(inicioGrupo, destGrupo, tiempo);

            cuadroTexto.transform.position = Vector3.Lerp(inicioCuadro, destCuadro, tiempo);

           

            yield return null;

        }



        // Asegurar posición final exacta

        grupoSuperior.transform.position = destGrupo;

        cuadroTexto.transform.position = destCuadro;

    }

}