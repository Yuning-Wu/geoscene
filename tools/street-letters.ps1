Add-Type -AssemblyName System.Drawing
$b=[System.Drawing.Bitmap]::new(2048,2048)
$g=[System.Drawing.Graphics]::FromImage($b)
$g.TextRenderingHint='AntiAliasGridFit'
$g.SmoothingMode='HighQuality'
$g.Clear([System.Drawing.Color]::White)
function brush($color){[System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml("#"+$color))}
$fmt=[System.Drawing.StringFormat]::new()
$fmt.Alignment='Center';$fmt.LineAlignment='Center'
function label($text,$x,$y,$size,$color,$font='Yu Gothic'){
 $f=[System.Drawing.Font]::new($font,$size,[System.Drawing.FontStyle]::Bold,[System.Drawing.GraphicsUnit]::Pixel)
 $g.DrawString($text,$f,(brush $color),[single]$x,[single]$y,$fmt);$f.Dispose()
}
$names='喫茶','焼鳥','麻雀','薬局','珈琲','楽器','酒場','眼鏡','本屋','洋服','焼肉','写真','時計','寿司','不動産','珈琲館'
$fg='eee3cb','ece9dd','ffdf88','fffefe','b69266','e8dbbf','ede4d4','1f3443','162f39','e4c783','fffaf2','f3f6ec','f8efc1','fee3ba','1d3c69','364b39'
$bg='213a34','982f21','283c4c','207f88','1b2524','4e3442','ad3126','e9ebd9','e1decd','222538','782e26','1d4a7e','8d2a21','232d36','eeeeea','ede7cc'
for($i=0;$i -lt 16;$i++){
 $x=$i*128
 $g.FillRectangle((brush $bg[$i]),$x,0,128,512)
 $g.FillRectangle((brush $fg[$i]),($x+13),24,102,3)
 $g.FillRectangle((brush $fg[$i]),($x+13),478,102,3)
 $n=$names[$i];$s=342/$n.Length
 for($j=0;$j -lt $n.Length;$j++){label ([string]$n[$j]) ($x+64) (65+$s*($j+0.5)) 98 $fg[$i]}
 label (''+($i%6+2)+'F') ($x+64) 441 35 $fg[$i] 'Arial'
}
$heads='歌舞伎町一番街','靖国通り','新宿三丁目','新宿東口','中央通り','新宿駅','大ガード','歌舞伎町'
$english='KABUKICHO ICHIBANGAI','Yasukuni-dori Ave.','Shinjuku 3','Shinjuku Sta. East Exit','Chuo-dori St.','Shinjuku Sta.','Shinjuku O guard','Kabukicho'
for($j=0;$j -lt 8;$j++){
 $x=($j%2)*1024;$y=512+256*[math]::Floor($j/2);$c='15518c';if($j -eq 0){$c='a31519'}
 $g.FillRectangle((brush $c),($x+5),($y+5),1014,246)
 label $heads[$j] ($x+512) ($y+99) 130 'ffffea'
 label $english[$j] ($x+512) ($y+206) 47 'ffffea' 'Arial'
}
$g.FillRectangle((brush '172329'),0,1536,2048,512)
for($i=0;$i -lt 4;$i++){
 $x=$i*512
 label (@('店内営業中','新宿珈琲','炭火焼鳥','本日の定食')[$i]) ($x+256) 1614 83 'f9ecd7'
 label (@('OPEN','C O F F E E','やきとり','ランチ')[$i]) ($x+256) 1749 92 'dfb580'
 label (@('10:00 – 22:00','BLEND   ¥450','生ビール   ¥590','11:30 – 14:00')[$i]) ($x+256) 1893 49 'e1d7c3'
 $g.FillRectangle((brush 'e6dfcf'),($x+42),1977,428,4)
}
$b.Save("$pwd/unity/Assets/survey/street/lettering.png",[System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose();$b.Dispose()
