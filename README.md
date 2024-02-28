# HandShot
* MR games made with Godot
* 由Godot製作的混合實境遊戲
### 專題簡介
```
由於一些人不喜歡用滑鼠遊玩遊戲，
他們認為滑鼠操作太過複雜、不熟悉。
利用便宜且容易獲得的Webcam拍攝肢體動作的操控，

工具：
使用Mediapipe手部辨識模型偵測使用者的手部:
根據傳回的關鍵點座標來移動視角，
再利用座標之間的角度、距離辨識手勢，
進行不同的攻擊施放、其他的動作與功能等。

遊戲主體在Godot上建構:
通過Godot靈活的場景系統與節點結構、
可以繼承、實例化場景的功能，
用更直觀、快速的方式組織遊戲。

程式腳本在VSCode上用C#編譯:
由於Godot本身的編譯器不夠完善，
所以使用官方推薦的VSCode以及提供的功能擴展。

平台:
Windows
```
### Work Process:
- [x] 1.確定專題題目 9/11
- [x] 2.尋找視覺辨識方法及測試 9/11-9/17
- [x] 3.學習Godot3D基礎 9/18-9/27
- [ ] 4.3D建模與動作導入 9/28-
```mermaid
gantt
    title work process
    研擬計畫:a1, 2023-09-11, 1d
    任務分配:a2, after a1, 4d
    視覺辨識方案抉擇:a3, after a2, 7d
    Godot3D基礎學習:a4, after a2, 14d
    3D模型/動畫方案抉擇:a5, after a2, 14d
    場景設計:a6, after a4 & a5, 14d
    玩家/敵人設計:a7, after a4 & a5, 14d
    視覺辨識連接/實作:a8, after a6 & a7, 14d
    測試:a9, after a8, 7d
```
### References/Resources:
>* Visual C# 2017 基礎必修課(適用2017/2015)
>* https://github.com/google/mediapipe  Mediapipe
