using System;

public class EndScreen : Window
{
    public event Action RestartButtonClicked;

    private void Awake()
    {
        Close();
    }

    protected override void OnButtonClick()
    {
        RestartButtonClicked?.Invoke();
    }
}
