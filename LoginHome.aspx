<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LoginHome.aspx.cs" Inherits="LoginHome" %>



<!DOCTYPE html>
<html lang="kn">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <meta name="theme-color" content="#10281d" />
    <title>Applications · Karnataka Forest Dept.</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600&family=Noto+Sans+Kannada:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="Styles/apps.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="apps">

            <!-- Top bar -->
            <header class="topbar">
                <div class="dept">
                    <svg class="dept-icon" viewBox="0 0 24 24" aria-hidden="true">
                        <path d="M12 2 7.5 8.5h2.2L5.5 14.5h3L4 20.5h6.5V23h3v-2.5H20l-4.5-6h3l-4.2-6h2.2z" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linejoin="round" />
                    </svg>
                    <span class="dept-text"><span lang="kn">ಕರ್ನಾಟಕ ಅರಣ್ಯ ಇಲಾಖೆ</span> · Forest Dept.</span>
                </div>
                <asp:LinkButton ID="btnLogout" runat="server" CssClass="logout" OnClick="btnLogout_Click" ToolTip="Logout" aria-label="Logout">
                    <svg viewBox="0 0 24 24" aria-hidden="true">
                        <path d="M10 4H5v16h5M9 12h11m-4-4 4 4-4 4" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" transform="translate(24 0) scale(-1 1)" />
                    </svg>
                </asp:LinkButton>
            </header>

            <!-- Heading -->
            <section class="intro">
                <h1 class="eyebrow">APPLICATIONS</h1>
                <p class="intro-text"><span lang="kn">ಮುಂದುವರಿಯಲು ಒಂದನ್ನು ಆಯ್ಕೆಮಾಡಿ</span> · Choose one to continue</p>
            </section>

            <!-- App grid -->
            <section class="grid" aria-label="Applications">
                <asp:LinkButton ID="btnGsfis" runat="server" CssClass="card" OnClick="btnGsfis_Click" CausesValidation="false">
                    <span class="ico"><svg viewBox="0 0 24 24"><path d="m12 3 9 5-9 5-9-5 9-5zM3 13l9 5 9-5" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round" stroke-linecap="round" /></svg></span>
                    <span class="card-kn" lang="kn">ಜಿಎಸ್‌ಎಫ್‌ಐಎಸ್</span>
                    <span class="card-en">GSFIS</span>
                </asp:LinkButton>

                <asp:LinkButton ID="btnCrfl" runat="server" CssClass="card" OnClick="btnCrfl_Click" CausesValidation="false">
                    <span class="ico"><svg viewBox="0 0 24 24"><path d="M7 3h7l5 5v13H7zM14 3v5h5M10 13h6M10 17h6" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round" stroke-linecap="round" /></svg></span>
                    <span class="card-kn" lang="kn">ಸಿಆರ್‌ಎಫ್‌ಎಲ್</span>
                    <span class="card-en">CRFL</span>
                </asp:LinkButton>

                <asp:LinkButton ID="btnAranyabhoomi" runat="server" CssClass="card" OnClick="btnAranyabhoomi_Click" CausesValidation="false">
                    <span class="ico"><svg viewBox="0 0 24 24"><rect x="4" y="4" width="7" height="7" rx="1.2" fill="none" stroke="currentColor" stroke-width="1.8" /><rect x="13" y="4" width="7" height="7" rx="1.2" fill="none" stroke="currentColor" stroke-width="1.8" /><rect x="4" y="13" width="7" height="7" rx="1.2" fill="none" stroke="currentColor" stroke-width="1.8" /><rect x="13" y="13" width="7" height="7" rx="1.2" fill="none" stroke="currentColor" stroke-width="1.8" /></svg></span>
                    <span class="card-kn" lang="kn">ಅರಣ್ಯಭೂಮಿ</span>
                    <span class="card-en">Aranyabhoomi</span>
                </asp:LinkButton>

                <asp:LinkButton ID="btnAranyaVyapti" runat="server" CssClass="card" OnClick="btnAranyaVyapti_Click" CausesValidation="false">
                    <span class="ico"><svg viewBox="0 0 24 24"><path d="M12 22s7-6.2 7-12a7 7 0 1 0-14 0c0 5.8 7 12 7 12z" fill="none" stroke="currentColor" stroke-width="1.8" /><circle cx="12" cy="10" r="2.6" fill="none" stroke="currentColor" stroke-width="1.8" /></svg></span>
                    <span class="card-kn" lang="kn">ಅರಣ್ಯ ವ್ಯಾಪ್ತಿ</span>
                    <span class="card-en">Aranya Vyapti</span>
                </asp:LinkButton>

                <asp:LinkButton ID="btnPendingPdfs" runat="server" CssClass="card card-wide" OnClick="btnPendingPdfs_Click" CausesValidation="false">
                    <span class="ico"><svg viewBox="0 0 24 24"><path d="M7 3h7l5 5v13H7zM14 3v5h5M9.5 17l2-3 1.5 2 1.5-2.5" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round" stroke-linecap="round" /></svg></span>
                    <span class="wide-text">
                        <span class="card-kn" lang="kn">ಸಹಿಗಾಗಿ ಬಾಕಿ ಇರುವ ಪಿಡಿಎಫ್</span>
                        <span class="card-en">Pending PDFs for signature</span>
                    </span>
                    <svg class="chev" viewBox="0 0 24 24" aria-hidden="true"><path d="m9 5 7 7-7 7" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" /></svg>
                </asp:LinkButton>
            </section>

            <!-- Officer footer -->
            <footer class="officer">
                <span class="avatar">
                    <svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="12" cy="8.5" r="3.6" fill="none" stroke="currentColor" stroke-width="1.8" /><path d="M5 20c.8-3.6 3.6-5.5 7-5.5s6.2 1.9 7 5.5" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" /></svg>
                </span>
                <span class="officer-info">
                    <asp:Label ID="lblOfficerName" runat="server" CssClass="officer-name" Text="[Officer name]" />
                    <asp:Label ID="lblOfficerRole" runat="server" CssClass="officer-role" Text="[Designation] · [Range / Division]" />
                </span>
            </footer>
        </main>
    </form>
</body>
</html>

