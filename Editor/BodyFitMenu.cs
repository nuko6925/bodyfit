// Editor/BodyFitMenu.cs
// Hierarchy の右クリックメニュー: Add Component を使わずに Body Fitter を付ける
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Hinata.BodyFit.Editor
{
    internal static class BodyFitMenu
    {
        const string Root = "GameObject/Body Fit/";

        /// <summary>MA の Setup Outfit を実行してから Body Fitter を付ける。</summary>
        [MenuItem(Root + "衣装を着せる (Setup Outfit + Body Fitter)", false, 0)]
        static void SetupAndAdd(MenuCommand cmd)
        {
            var go = cmd.context as GameObject;
            if (go == null) return;
            if (!RunSetupOutfit(go))
            {
                EditorUtility.DisplayDialog("Body Fit",
                    "Modular Avatar の Setup Outfit を実行できませんでした。\n" +
                    "衣装を右クリック → Modular Avatar → Setup Outfit を先に実行してから、\n" +
                    "Body Fit → Body Fitter を追加 を使ってください。", "OK");
                return;
            }
            AddFitter(go);
        }

        /// <summary>Setup Outfit 済みの衣装に Body Fitter を付ける。</summary>
        [MenuItem(Root + "Body Fitter を追加", false, 1)]
        static void Add(MenuCommand cmd)
        {
            var go = cmd.context as GameObject;
            if (go == null) return;
            AddFitter(go);
        }

        [MenuItem(Root + "衣装を着せる (Setup Outfit + Body Fitter)", true)]
        [MenuItem(Root + "Body Fitter を追加", true)]
        static bool Validate() => Selection.activeGameObject != null && Selection.activeGameObject.scene.IsValid();

        static void AddFitter(GameObject go)
        {
            var fitter = go.GetComponent<BodyFitter>();
            if (fitter == null) fitter = Undo.AddComponent<BodyFitter>(go);
            // 追加したら Inspector に Body Fitter が出るようにする (そのままプレビューを押せる)
            Selection.activeGameObject = go;
            EditorGUIUtility.PingObject(go);
        }

        /// <summary>
        /// MA の Setup Outfit (公開 API: nadena.dev.modular_avatar.core.editor.SetupOutfit.SetupOutfitUI) を呼ぶ。
        /// MA のバージョン違いに備えて、見つからなければメニュー項目の実行で代用する。
        /// </summary>
        static bool RunSetupOutfit(GameObject go)
        {
            try
            {
                var type = Type.GetType("nadena.dev.modular_avatar.core.editor.SetupOutfit, nadena.dev.modular-avatar.core.editor");
                var method = type?.GetMethod("SetupOutfitUI", BindingFlags.Public | BindingFlags.Static, null,
                                             new[] { typeof(GameObject) }, null);
                if (method != null)
                {
                    method.Invoke(null, new object[] { go });
                    return true;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[BodyFit] Setup Outfit の呼び出しに失敗: " + (e.InnerException?.Message ?? e.Message));
            }

            Selection.activeGameObject = go;
            return EditorApplication.ExecuteMenuItem("GameObject/Modular Avatar/Setup Outfit") ||
                   EditorApplication.ExecuteMenuItem("GameObject/ModularAvatar/Setup Outfit");
        }
    }
}
