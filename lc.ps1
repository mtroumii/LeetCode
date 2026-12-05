param([string]$Command, [string]$Arg1, [string]$Slug, [string]$Difficulty, [string]$Tags)
Set-Location $PSScriptRoot

if ($Command -eq "new") {
    $num = [int]$Arg1
    $id = "{0:D4}" -f $num
    $dir = "problems/$id-$Slug"
    if (Test-Path $dir) { throw "$dir existe deja" }
    New-Item -ItemType Directory $dir | Out-Null

    $readme = "# $num. $Slug", "",
        "- Lien : https://leetcode.com/problems/$Slug/",
        "- Difficulte : $Difficulty",
        "- Themes : $Tags", "", "## Approche"
    $readme | Set-Content "$dir/README.md" -Encoding utf8

    $solution = "namespace LeetCode.P$id;", "",
        "public class Solution", "{", "}"
    $solution | Set-Content "$dir/Solution.cs" -Encoding utf8

    $tests = "namespace LeetCode.P$id;", "",
        "public class SolutionTests", "{",
        "    [Fact]", "    public void Example1()", "    {", "    }", "}"
    $tests | Set-Content "$dir/SolutionTests.cs" -Encoding utf8

    Write-Host "OK : $dir cree" -ForegroundColor Green
}
elseif ($Command -eq "push") {
    dotnet test
    if ($LASTEXITCODE -ne 0) { throw "Tests en echec : push annule" }

    $rows = Get-ChildItem problems -Directory | Sort-Object Name | ForEach-Object {
        $text = Get-Content "$($_.FullName)/README.md"
        $diff = ($text -match '^- Difficulte') -replace '^.*?:\s*'
        $th = ($text -match '^- Themes') -replace '^.*?:\s*'
        "| [$($_.Name)](problems/$($_.Name)) | $diff | $th |"
    }
    @("# LeetCode en C#", "", "| Probleme | Difficulte | Themes |", "|---|---|---|") + $rows |
        Set-Content README.md -Encoding utf8

    git add .
    git commit -m $(if ($Arg1) { $Arg1 } else { "Nouvelle solution" })
    git push -u origin main
}
else {
    Write-Host "Usage : .\lc.ps1 new <num> <slug> <difficulte> <themes>  ou  .\lc.ps1 push <message>"
}