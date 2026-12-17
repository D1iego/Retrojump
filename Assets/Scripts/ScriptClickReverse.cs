using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))] // Asegura que haya un collider para detectar el clic
public class ScriptClickReverse : MonoBehaviour
{
    [Header("Referencias de Objetos")]
    [Tooltip("Arrastra aquí el objeto padre que contiene las 3 imágenes superiores (GrupoMenuSuperior).")]
    [SerializeField] private GameObject grupoSuperior;
    
    [Tooltip("Arrastra aquí el cuadro de texto café (CuadroTextoFondo).")]
    [SerializeField] private GameObject cuadroTexto;

    [Header("Configuración de Animación")]
    [SerializeField] private float velocidadAnimacion = 0.5f; // Segundos que tarda la animación

    private Vector3 posOriginalGrupoSuperior;
    private Vector3 posOriginalCuadro;
    private Coroutine corrutinaAnimacion;

    void Start()
    {
        // Guardar las posiciones originales al inicio
        if (grupoSuperior != null) posOriginalGrupoSuperior = grupoSuperior.transform.position;
        if (cuadroTexto != null) posOriginalCuadro = cuadroTexto.transform.position;
    }

    // Al hacer clic sobre el botón "Regresar" (este objeto)
    private void OnMouseDown()
    {
        EjecutarMovimientoContrario();
    }

    public void EjecutarMovimientoContrario()
    {
        if (grupoSuperior == null || cuadroTexto == null)
        {
            Debug.LogError("Faltan referencias de objetos en el script ScriptRegresarManager.");
            return;
        }

        // Detener la animación si ya se estaba ejecutando para evitar conflictos
        if (corrutinaAnimacion != null) StopCoroutine(corrutinaAnimacion);

        corrutinaAnimacion = StartCoroutine(AnimarMovimiento(posOriginalGrupoSuperior, posOriginalCuadro));
    }

    private IEnumerator AnimarMovimiento(Vector3 destGrupo, Vector3 destCuadro)
    {
        float tiempo = 0;
        Vector3 inicioGrupo = grupoSuperior.transform.position;
        Vector3 inicioCuadro = cuadroTexto.transform.position;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / velocidadAnimacion;
            
            // Interpolación matemática (Lerp) para un desplazamiento suave por frame
            grupoSuperior.transform.position = Vector3.Lerp(inicioGrupo, destGrupo, tiempo);
            cuadroTexto.transform.position = Vector3.Lerp(inicioCuadro, destCuadro, tiempo);
            
            yield return null;
        }

        // Forzar posición final exacta para evitar desajustes por decimales
        grupoSuperior.transform.position = destGrupo;
        cuadroTexto.transform.position = destCuadro;
    }
}
