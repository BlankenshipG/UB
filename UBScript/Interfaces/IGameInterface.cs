using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBScript.EventArgs;

namespace UBScript.Interfaces {
    /// <summary>
    /// Interface for interacting with game clients. AC game clients can implement this interface to 
    /// allow for ubscripts support.
    /// </summary>
    public interface IGameInterface : IDisposable {
        /// <summary>
        /// Called when the script interface is shutting down. Do cleanup and unsubscribe from events here.
        /// </summary>
        event EventHandler<System.EventArgs> OnShutdown;

        /// <summary>
        /// Called when your character has started logging into the game.
        /// </summary>
        event EventHandler<LoginEventArgs> OnLogin;

        /// <summary>
        /// Called when your character has completely logged into the game.
        /// </summary>
        event EventHandler<LoginCompleteEventArgs> OnLoginComplete;

        /// <summary>
        /// Called when your character has logged out of the game.
        /// </summary>
        event EventHandler<System.EventArgs> OnLogout;

        /// <summary>
        /// Information / events related to the logged in character.  Will be null if your aren't logged in.
        /// </summary>
        ICharacterInterface Character { get; }

        /// <summary>
        /// Information / events about the world. Will be null if you aren't logged in
        /// </summary>
        IWorldInterface World { get; }

        /// <summary>
        /// The name of the server this client is connected to
        /// </summary>
        string ServerName { get; }

        /// <summary>
        /// The account name this client is logged in as
        /// </summary>
        string AccountName { get; }

        /// <summary>
        /// Current client state
        /// </summary>
        ClientState CurrentClientState { get; }

        /// <summary>
        /// Log text
        /// </summary>
        /// <param name="text"></param>
        void LogText(string text);
    }
}
