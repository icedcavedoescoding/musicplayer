using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using NetCoreAudio;

namespace Musicplayer;


public partial class MainWindow : Window
{
    private readonly Player _player;
    
    private bool isItPlaying;
    
    private string musicPath = "Assets/music.mp3";

   
    public MainWindow()
    {
        InitializeComponent();
        _player = new Player();
    }
    public void playAndStopMusic(object sender, RoutedEventArgs e)
    {
       _player.Play(musicPath);
       isItPlaying = true;
    }

    
}