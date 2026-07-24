/* TODO ERROR: Skipped IfDirectiveTrivia */
using System;
using System.Diagnostics;
using System.Web;
using Microsoft.VisualBasic;

namespace WebApplication2.My
{
    /// <summary>
    /// Module used to define the properties that are available in the My Namespace for Web projects.
    /// </summary>
    /// <remarks></remarks>
    [HideModuleName()]
    static class MyWebExtension
    {
        private static MyProject.ThreadSafeObjectProvider<Microsoft.VisualBasic.Devices.ServerComputer> s_Computer = new MyProject.ThreadSafeObjectProvider<Microsoft.VisualBasic.Devices.ServerComputer>();
        private static MyProject.ThreadSafeObjectProvider<Microsoft.VisualBasic.ApplicationServices.WebUser> s_User = new MyProject.ThreadSafeObjectProvider<Microsoft.VisualBasic.ApplicationServices.WebUser>();
        private static MyProject.ThreadSafeObjectProvider<Microsoft.VisualBasic.Logging.AspLog> s_Log = new MyProject.ThreadSafeObjectProvider<Microsoft.VisualBasic.Logging.AspLog>();
        private static MyProject.ThreadSafeObjectProvider<MyApplication> s_Application = new MyProject.ThreadSafeObjectProvider<MyApplication>();

        /// <summary>
        /// Returns information about the current application.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        internal static MyApplication Application
        {
            get
            {
                return s_Application.GetInstance;
            }
        }

        /// <summary>
        /// Returns information about the host computer.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        internal static Microsoft.VisualBasic.Devices.ServerComputer Computer
        {
            get
            {
                return s_Computer.GetInstance;
            }
        }
        /// <summary>
        /// Returns information for the current Web user.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        internal static Microsoft.VisualBasic.ApplicationServices.WebUser User
        {
            get
            {
                return s_User.GetInstance;
            }
        }
        /// <summary>
        /// Returns Request object.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        [System.ComponentModel.Design.HelpKeyword("My.Request")]
        internal static HttpRequest Request
        {
            [DebuggerHidden()]
            get
            {
                var CurrentContext = HttpContext.Current;
                if (CurrentContext is object)
                {
                    return CurrentContext.Request;
                }

                return null;
            }
        }
        /// <summary>
        /// Returns Response object.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        [System.ComponentModel.Design.HelpKeyword("My.Response")]
        internal static HttpResponse Response
        {
            [DebuggerHidden()]
            get
            {
                var CurrentContext = HttpContext.Current;
                if (CurrentContext is object)
                {
                    return CurrentContext.Response;
                }

                return null;
            }
        }
        /// <summary>
        /// Returns the Asp log object.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        internal static Microsoft.VisualBasic.Logging.AspLog Log
        {
            [DebuggerHidden()]
            get
            {
                return s_Log.GetInstance;
            }
        }

        /// <summary>
        /// Provides access to WebServices added to this project.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        [System.ComponentModel.Design.HelpKeyword("My.WebServices")]
        internal static MyWebServices WebServices
        {
            [DebuggerHidden()]
            get
            {
                return m_MyWebServicesObjectProvider.GetInstance;
            }
        }

        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        [MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
        [System.Runtime.CompilerServices.CompilerGenerated()]
        internal sealed class MyWebServices
        {
            [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
            [DebuggerHidden()]
            public override bool Equals(object o)
            {
                return base.Equals(o);
            }

            [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
            [DebuggerHidden()]
            public override int GetHashCode()
            {
                return base.GetHashCode();
            }

            [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
            [DebuggerHidden()]
            internal new Type GetType()
            {
                return typeof(MyWebServices);
            }

            [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
            [DebuggerHidden()]
            public override string ToString()
            {
                return base.ToString();
            }

            [DebuggerHidden()]
            private static T Create__Instance__<T>(T instance) where T : new()
            {
                if (instance is null)
                {
                    return new T();
                }
                else
                {
                    return instance;
                }
            }

            [DebuggerHidden()]
            private void Dispose__Instance__<T>(ref T instance)
            {
                instance = default;
            }

            [DebuggerHidden()]
            [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
            public MyWebServices() : base()
            {
            }
        }

        [System.Runtime.CompilerServices.CompilerGenerated()]
        private readonly static MyProject.ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider = new MyProject.ThreadSafeObjectProvider<MyWebServices>();
    }

    [System.Runtime.CompilerServices.CompilerGenerated()]
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    internal partial class MyApplication : Microsoft.VisualBasic.ApplicationServices.ApplicationBase
    {
    }
}

/* TODO ERROR: Skipped EndIfDirectiveTrivia */