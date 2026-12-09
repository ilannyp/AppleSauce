using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateManager : Singleton<GameStateManager>
{
    public enum GameState
    {
        SplashScreen_GS = 0,
        TransitionScreen_GS,
        MainMenu_GS,
        Game_GS
    }

    public enum MatchStatus
    {
        Player1Win = 0,
        Player2Win = 1,
        Tie,
        Ongoing
    }
    [SerializeField] List<string> sceneNameList = new List<string>(4);
    [SerializeField] GameState gameState;
    [SerializeField] CanvasGroup fadeScreen;   // drag the FadeScreen object here
    [SerializeField] float fadeDuration = 0.5f;

    [SerializeField] MatchStatus matchStatus;

    protected override void Awake()
    {
        base.Awake();
        if (SceneManager.GetActiveScene().name == sceneNameList[0])
        {
            gameState = GameState.SplashScreen_GS;
        }
        else if (SceneManager.GetActiveScene().name == sceneNameList[1])
        {
            gameState = GameState.TransitionScreen_GS;
        }
        else if (SceneManager.GetActiveScene().name == sceneNameList[2])
        {
            gameState = GameState.MainMenu_GS;
        }
        else if (SceneManager.GetActiveScene().name == sceneNameList[3])
        {
            MatchStart();
            gameState = GameState.Game_GS;
        }

    }

    #region Match
    public MatchStatus GetMatchStatus()
    {
        return matchStatus;
    }
    public void MatchStart()
    {
        matchStatus = MatchStatus.Ongoing;
    }

    public void MatchEnd(MatchStatus newMatchStatus) //only called when there is a win lose or tie
    {
        matchStatus = newMatchStatus;
        FindAnyObjectByType<SubMenuManager>().SetSubMenuState((int)SubMenuManager.SubMenuStates.GameEnd_SMS);
    }
    public void MatchEnd(int newMatchStatus) //only called when there is a win lose or tie
    {
        matchStatus = (MatchStatus)newMatchStatus;
        FindAnyObjectByType<SubMenuManager>().SetSubMenuState((int)SubMenuManager.SubMenuStates.GameEnd_SMS);
    }
    #endregion

    #region GameState
    public GameState GetGameState()
        {
            return gameState;
        }
        public void SetGameState(int newState)
        {
            gameState = (GameState)newState;
            StartCoroutine(LoadSceneWithTransition(sceneNameList[newState]));
        }
        private IEnumerator LoadSceneWithTransition(string targetSceneName)
        {
            yield return StartCoroutine(FadeOut(fadeDuration));
            AsyncOperation transitionLoad = SceneManager.LoadSceneAsync(sceneNameList[1]);
            while (!transitionLoad.isDone)
            {
                yield return null;
            }
            AsyncOperation operation = SceneManager.LoadSceneAsync(targetSceneName);
            operation.allowSceneActivation = false;
            while (operation.progress < 0.9f)
            {
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);

            operation.allowSceneActivation = true;
            while (!operation.isDone)
            {
                yield return null;
            }

            yield return StartCoroutine(FadeIn(fadeDuration));
        }
        private IEnumerator FadeOut(float duration)
        {
            fadeScreen.blocksRaycasts = true;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                fadeScreen.alpha = Mathf.Clamp01(t / duration);
                yield return null;
            }
            fadeScreen.alpha = 1f;
        }
        private IEnumerator FadeIn(float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                fadeScreen.alpha = 1f - Mathf.Clamp01(t / duration);
                yield return null;
            }
            fadeScreen.alpha = 0f;
            fadeScreen.blocksRaycasts = false;
        }
    #endregion
}
