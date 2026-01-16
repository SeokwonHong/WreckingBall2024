using UnityEditor;
using UnityEngine;

public class ResetRotationOnImportAllChildren : AssetPostprocessor
{
    void OnPostprocessModel(GameObject importedObject)
    {
        // 모든 하위 오브젝트의 회전을 0,0,0으로 설정
        ResetRotationRecursive(importedObject.transform);
    }

    private void ResetRotationRecursive(Transform parent)
    {
        // 현재 오브젝트의 회전 초기화
        parent.rotation = Quaternion.Euler(0, 0, 0);

        // 모든 자식 오브젝트에 대해 재귀적으로 회전을 초기화
        foreach (Transform child in parent)
        {
            ResetRotationRecursive(child);
        }
    }
}
