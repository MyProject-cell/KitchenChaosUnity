using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;
using System;

public class DiagnosticScript
{
    [MenuItem("Outils/Verifier Compilation et Script")]
    public static void CheckProjectStatus()
    {
        Debug.Log("=== DÉBUT DU DIAGNOSTIC UNITY ===");

        // 1. Vérifie si Unity est en train de compiler
        if (EditorApplication.isCompiling)
        {
            Debug.LogWarning("Unity est actuellement en train de compiler. Attends quelques secondes et relance.");
            return;
        }

        // 2. Vérifie s'il y a des erreurs de compilation globales
        if (EditorUtility.scriptCompilationFailed)
        {
            Debug.LogError("ÉCHEC : Il y a au moins une erreur de compilation dans le projet ! Tant qu'elle n'est pas corrigée, aucun script ne peut être ajouté.");
        }
        else
        {
            Debug.Log("SUCCÈS : Aucune erreur de compilation détectée dans le projet.");
        }

        // 3. Vérifie si la classe exacte existe dans la mémoire d'Unity
        string className = "DeleveryManagerSingelUI";
        Type scriptType = Type.GetType(className + ", Assembly-CSharp");

        if (scriptType != null)
        {
            Debug.Log($"SUCCÈS : La classe '{className}' est bien compilée et reconnue par Unity !");

            // Vérifie si elle hérite bien de MonoBehaviour
            if (scriptType.IsSubclassOf(typeof(MonoBehaviour)))
            {
                Debug.Log($"SUCCÈS : '{className}' est un MonoBehaviour valide. Tu peux l'attacher via 'Add Component'.");
            }
            else
            {
                Debug.LogError($"ERREUR : '{className}' n'hérite pas de MonoBehaviour.");
            }
        }
        else
        {
            Debug.LogError($"INTROUVABLE : Unity ne trouve pas la classe '{className}'. Vérifie que le fichier n'est pas dans un dossier 'Editor' et que le nom du fichier correspond exactement.");
        }

        Debug.Log("=== FIN DU DIAGNOSTIC ===");
    }
}