if (window.IsBetaSite) {
  document.getElementById("autocollapse").style.backgroundColor = "darkred";
  document.getElementsByClassName("navbar-brand")[0].innerHTML = "<img src='" + window.siteBaseURL + "images/logo-beta.png' />";
}