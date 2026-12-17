using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))] // Asegura que haya un collider
public class ScriptLevelMovementManager : MonoBehaviour
{
    [Header("Referencias de Objetos")]
    [Tooltip("Arrastra aquí el objeto padre que contiene las 3 imágenes superiores (GrupoMenuSuperior).")]
    [SerializeField] private GameObject grupoSuperior;
    
    [Tooltip("Arrastra aquí el cuadro de texto café (CuadroTextoFondo).")]
    [SerializeField] private GameObject cuadroTexto;

    [Header("Configuración de Animación")]
    [SerializeField] private float velocidadAnimacion = 0.5f; // Segundos que tarda la animación
    private Coroutine corrutinaAnimacion;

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

        // Cada flecha oculta su tarjeta y centra la siguiente, incluso al volver.
        var origen = grupoSuperior.transform.position;
        var destino = cuadroTexto.transform.position;
        var actual = grupoSuperior.GetComponentInChildren<CambiarEscena>();
        var siguiente = cuadroTexto.GetComponentInChildren<CambiarEscena>();
        if (!actual || !siguiente) return;
        float lado = Mathf.Sign(siguiente.transform.position.x - actual.transform.position.x);
        origen.x -= actual.transform.position.x + lado * 24f;
        destino.x -= siguiente.transform.position.x;
        corrutinaAnimacion = StartCoroutine(AnimarMovimiento(origen, destino));
    }

    private IEnumerator AnimarMovimiento(Vector3 destGrupo, Vector3 destCuadro)
    {
        float tiempo = 0;
        Vector3 inicioGrupo = grupoSuperior.transform.position;
        Vector3 inicioCuadro = cuadroTexto.transform.position;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / velocidadAnimacion;
            
            // Lerp moverá los objetos suavemente, pero como el inicio.y y el destino.y son iguales, Y no cambiará en absoluto
            grupoSuperior.transform.position = Vector3.Lerp(inicioGrupo, destGrupo, tiempo);
            cuadroTexto.transform.position = Vector3.Lerp(inicioCuadro, destCuadro, tiempo);
            
            yield return null;
        }

        // Asegurar posición final exacta
        grupoSuperior.transform.position = destGrupo;
        cuadroTexto.transform.position = destCuadro;
    }
}
