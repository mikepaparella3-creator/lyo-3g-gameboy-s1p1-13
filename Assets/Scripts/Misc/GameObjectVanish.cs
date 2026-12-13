using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectVanish : MonoBehaviour
{
    [SerializeField] float delay, vanishSpeed;
    [SerializeField] Renderer targetRenderer;

    public void StartVanish()
    {
        StartCoroutine(StartVanishCo());
    }

    IEnumerator StartVanishCo()
    {
        yield return new WaitForSeconds(delay);
        StartCoroutine(VanishProcess());
    }

    private IEnumerator VanishProcess()
    {
        Material material = targetRenderer.material;
        SetMaterialTrasparent(material);
        Color newColor = material.color;

        while (material.color.a > 0)
        {
            newColor.a -= vanishSpeed * Time.deltaTime;
            material.color = newColor;

            yield return null;
        }

        Destroy(gameObject);
    }

    void SetMaterialTrasparent(Material material)
    {
        material.SetFloat("_Mode", 3);
        material.SetFloat("_Glossiness", 0f);
        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.DisableKeyword("_ALPHATEST_ON");
        material.DisableKeyword("_ALPHABLEND_ON");
        material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }

    void SetMaterialTrasparent2(Material material)
    {
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }
}
