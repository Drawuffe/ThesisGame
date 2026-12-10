using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;

[InitializeOnLoad]
public class QuickSceneSwitcher
{
    //inspired and heavily referenced from Own Way Games on instagram
    private static readonly List<EditorBuildSettingsScene> _scenes = new();
    private static Vector2 _scrollPos;
    private static GUIStyle _nameStyle;
    private static GUIStyle _activeNameStyle;

    //made edits to the sizing and display to better suite my work style
    private const int MaxVisible = 5;
    private const float RowWidth = 120;
    private const float RowHeight = 34;
    private const float ScrollbarWidth = 15f;
    private const float Padding = 10f;
    private const float BottomOffset = 34f;

    // keep the style settings from original because they match the unity style guide and match the look of the inspector
    private static readonly Color RowColor = new Color(0.22f, 0.22f, 0.22f, 0.95f);
    private static readonly Color HoverColor = new Color(0.50f, 0.50f, 0.50f, 0.98f);
    private static readonly Color ActiveColor = new Color(0.36f, 0.36f, 0.36f, 0.98f);
    private static readonly Color DividerColor = new Color(0f, 0f, 0f, 0.25f);
    private static readonly Color TrackColor = new Color(0.16f, 0.16f, 0.16f, 1f);

    static QuickSceneSwitcher()
    {
        //access the list of all the scenes in the building settings and adds them to a list
        EditorBuildSettings.sceneListChanged += RefreshSceneList;
        SceneView.duringSceneGui += OnSceneGUI;
        RefreshSceneList();
    }

    private static void RefreshSceneList()
    {
        //Updates the list when there is a change to the buiding editor
        _scenes.Clear();
        foreach (var scene in EditorBuildSettings.scenes)
            if (scene.enabled)
                _scenes.Add(scene);
    }

    private static void EnsureStyles()
    {
        //style guide for the visuals of the tool
        if (_nameStyle != null) return;

        _nameStyle = new GUIStyle(EditorStyles.label)
        {
            fontSize = 11,
            alignment = TextAnchor.MiddleLeft,
            clipping = TextClipping.Clip,
            normal = { textColor = new Color(0.85f, 0.85f, 0.85f) }
        };

        _activeNameStyle = new GUIStyle(_nameStyle)
        {
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };
    }

    private static void DrawRow(Rect rect, string sceneName, bool isActive, bool disabled)
    {
        //draws in the editor
        bool hover = !isActive && !disabled && rect.Contains(Event.current.mousePosition);

        Color prev = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, disabled && !isActive ? 0.5f : 1f);

        EditorGUI.DrawRect(rect, isActive ? ActiveColor : hover ? HoverColor : RowColor);
        EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), DividerColor);

        Texture icon = EditorGUIUtility.IconContent("SceneAsset Icon").image;
        if (icon != null)
            GUI.DrawTexture(new Rect(rect.x + 6f, rect.y + (rect.height - 16f) * 0.5f, 16f, 16f), icon, ScaleMode.ScaleToFit);

        GUI.Label(new Rect(rect.x + 26f, rect.y, rect.width - 32f, rect.height), sceneName, isActive ? _activeNameStyle : _nameStyle);

        GUI.color = prev;
    }

    private static void OnSceneGUI(SceneView sceneView)
    {
        //makes the tool react when a button is clicked and changes the scenes with the tool visuals
        if (_scenes.Count == 0) return;

        EnsureStyles();
        sceneView.wantsMouseMove = true;

        bool disabled = EditorApplication.isPlayingOrWillChangePlaymode
                        || EditorApplication.isUpdating
                        || EditorApplication.isCompiling;

        bool needsScroll = _scenes.Count > MaxVisible;
        float panelWidth = RowWidth + (needsScroll ? ScrollbarWidth : 0f);
        float panelHeight = Mathf.Min(_scenes.Count, MaxVisible) * RowHeight;

        var panelRect = new Rect(
            sceneView.position.width - panelWidth - Padding,
            sceneView.position.height - panelHeight - BottomOffset,
            panelWidth,
            panelHeight
        );

        Event e = Event.current;
        if (e.type == EventType.MouseMove && panelRect.Contains(e.mousePosition))
            sceneView.Repaint();

        string activePath = EditorSceneManager.GetActiveScene().path;

        Handles.BeginGUI();
        GUILayout.BeginArea(panelRect);

        if (needsScroll && e.type == EventType.Repaint)
            EditorGUI.DrawRect(new Rect(RowWidth, 0f, ScrollbarWidth, panelHeight), TrackColor);

        _scrollPos = GUILayout.BeginScrollView(_scrollPos, GUIStyle.none, GUI.skin.verticalScrollbar);

        //matches the scene to the buttons with the list of scenes
        foreach (var scene in _scenes)
        {
            Rect row = GUILayoutUtility.GetRect(RowWidth, RowHeight, GUILayout.Width(RowWidth));
            bool isActive = scene.path == activePath;

            if (e.type == EventType.Repaint)
                DrawRow(row, Path.GetFileNameWithoutExtension(scene.path), isActive, disabled);

            EditorGUI.BeginDisabledGroup(isActive || disabled);
            if (GUI.Button(row, GUIContent.none, GUIStyle.none))
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    EditorSceneManager.OpenScene(scene.path);
                    GUIUtility.ExitGUI();
                }
            }
            EditorGUI.EndDisabledGroup();
        }

        GUILayout.EndScrollView();
        GUILayout.EndArea();
        Handles.EndGUI();
    }
}