<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" %>

<!DOCTYPE html>
<html lang="kn">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <meta name="theme-color" content="#10281d" />
    <title>ಅರಣ್ಯ ವ್ಯಾಪ್ತಿ · Aranya Vyapti</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600&family=Noto+Sans+Kannada:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="Styles/aranya.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="screen">

            <!-- Department header -->
            <header class="dept">
                <svg class="dept-icon" viewBox="0 0 24 24" aria-hidden="true">
                    <path d="M12 2 7.5 8.5h2.2L5.5 14.5h3L4 20.5h6.5V23h3v-2.5H20l-4.5-6h3l-4.2-6h2.2z" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linejoin="round" />
                </svg>
                <span class="dept-text">ಕರ್ನಾಟಕ ಅರಣ್ಯ ಇಲಾಖೆ · Karnataka Forest Dept.</span>
            </header>

            <!-- Map illustration -->
            <section class="hero" aria-hidden="true">
                <svg class="map" viewBox="240 195 305 460" xmlns="http://www.w3.org/2000/svg">
                    <polygon class="map-body"
                        points="313,208 406,203 525,233 534,291 497,328 487,382 441,470 460,518 410,593 334,648 304,613 268,520 249,402 285,300 305,257" />
                    <polygon class="map-strip"
                        points="305,257 332,285 310,410 308,455 325,540 354,622 334,648 304,613 268,520 249,402 285,300" />
                    <polygon class="map-outline" fill="none"
                        points="313,208 406,203 525,233 534,291 497,328 487,382 441,470 460,518 410,593 334,648 304,613 268,520 249,402 285,300 305,257" />
                    <g class="map-dash">
                        <polyline points="332,283 435,310 487,380" />
                        <polyline points="320,338 440,375 460,420" />
                        <polyline points="310,392 440,420 445,470" />
                        <polyline points="307,456 440,480" />
                        <polyline points="330,575 412,575" />
                    </g>
                    <circle class="dot" cx="388" cy="310" r="9" />
                    <circle class="dot" cx="442" cy="374" r="9" />
                    <circle class="dot" cx="369" cy="438" r="9" />
                    <circle class="dot" cx="360" cy="547" r="9" />
                    <circle class="dot you" cx="318" cy="419" r="9" />
                </svg>
            </section>

            <!-- Content: title + actions -->
            <section class="content">
                <div class="title-block">
                    <h1 class="title-kn" lang="kn">ಅರಣ್ಯ ವ್ಯಾಪ್ತಿ</h1>
                    <p class="title-en">ARANYA VYAPTI</p>
                    <p class="tag-en">Know forests in your jurisdiction</p>
                    <p class="tag-kn" lang="kn">ನಿಮ್ಮ ವ್ಯಾಪ್ತಿಯ ಅರಣ್ಯಗಳನ್ನು ತಿಳಿಯಿರಿ</p>
                </div>

                <div class="actions">
                    <asp:LinkButton ID="btnFind" runat="server" CssClass="btn btn-primary" OnClick="btnFind_Click">
                        <svg class="btn-icon" viewBox="0 0 24 24" aria-hidden="true">
                            <path d="M12 22s7-6.2 7-12a7 7 0 1 0-14 0c0 5.8 7 12 7 12z" fill="none" stroke="currentColor" stroke-width="1.8" />
                            <circle cx="12" cy="10" r="2.6" fill="none" stroke="currentColor" stroke-width="1.8" />
                        </svg>
                        <span class="btn-label">
                            <span class="btn-kn" lang="kn">ಅರಣ್ಯ ವ್ಯಾಪ್ತಿ ಹುಡುಕಿ</span>
                            <span class="btn-en">Find forest jurisdiction</span>
                        </span>
                    </asp:LinkButton>

                    <nav class="chips" aria-label="Jurisdiction levels">
                        <asp:HyperLink runat="server" CssClass="chip" NavigateUrl="~/Find.aspx?level=circle"><span lang="kn">ವೃತ್ತ</span> · Circle</asp:HyperLink>
                        <asp:HyperLink runat="server" CssClass="chip" NavigateUrl="~/Find.aspx?level=division"><span lang="kn">ವಿಭಾಗ</span> · Division</asp:HyperLink>
                        <asp:HyperLink runat="server" CssClass="chip" NavigateUrl="~/Find.aspx?level=range"><span lang="kn">ವಲಯ</span> · Range</asp:HyperLink>
                        <asp:HyperLink runat="server" CssClass="chip" NavigateUrl="~/Find.aspx?level=section"><span lang="kn">ಉಪವಲಯ</span> · Section</asp:HyperLink>
                        <asp:HyperLink runat="server" CssClass="chip" NavigateUrl="~/Find.aspx?level=beat"><span lang="kn">ಬೀಟ್</span> · Beat</asp:HyperLink>
                    </nav>

                    <asp:LinkButton ID="btnLogin" runat="server" CssClass="btn btn-outline" OnClick="btnLogin_Click">
                        <svg class="btn-icon" viewBox="0 0 24 24" aria-hidden="true">
                            <path d="M10 4H5v16h5M9 12h11m-4-4 4 4-4 4" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" />
                        </svg>
                        <span class="btn-label">
                            <span class="btn-kn" lang="kn">ಅಧಿಕಾರಿ ಲಾಗಿನ್</span>
                            <span class="btn-en">Officer login</span>
                        </span>
                    </asp:LinkButton>
                </div>
            </section>
        </main>
    </form>
</body>
</html>
