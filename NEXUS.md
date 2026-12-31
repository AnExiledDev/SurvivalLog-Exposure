Name: Exposure
Summary: Stay out longer on expeditions: set how much slower the Exposure bar fills over time and from searches, and whether running adds any, or pick a preset from Default to Hardcore. A fresh install keeps the normal exposure. It also shows real numbers on the bar, the cost of each search, warnings at the percents you pick and a trip summary.

Description (BBCode):
[center][img]https://sldb.core-directive.com/media/save/1-save-safe.png[/img][/center]

Always running out of time on an expedition before you have seen half the map? Exposure slows down how fast the Exposure bar fills, so you can stay out longer and search more before the zombies find you.

A fresh install keeps the normal exposure. Set [font=Courier New]Preset[/font] to [b]Relaxed[/b] or [b]Tourist[/b], or change [font=Courier New]TimeSlowdown[/font] and [font=Courier New]LootSlowdown[/font] yourself, to make the bar fill slower. The numbers on the bar, the search costs, the warnings and the trip summary work from the start.

[size=5]Main features[/size]
[list]
[*][b]Slower exposure over time[/b]: you set how many times slower exposure rises while you're out.[/*]
[*][b]No exposure from running[/b]: set [font=Courier New]RunningAddsExposure[/font] to false and running costs the same as walking.[/*]
[*][b]Slower exposure from searching and looting[/b]: the exposure added at once by searching, looting, events and throwing Molotovs or Stun Grenades is divided by the number you set. The game asks before a throw that would fill the bar, and it counts the slowed amount.[/*]
[*][b]Nothing lost to rounding[/b]: when a slowed amount leaves a fraction, the fraction is kept and added to the next one.[/*]
[*][b]Lowering exposure still works[/b]: anything that lowers exposure lowers it by the full amount.[/*]
[*][b]A setting for each kind[/b]: every slowdown goes from the game's rate up to 100 times slower, and searching, picking up, breaking in and events can each have their own.[/*]
[*][b]Presets[/b]: Default (the normal exposure), Relaxed (half the exposure, running adds none), Tourist (a fifth of the exposure, running adds none) and Hardcore (a third faster than normal).[/*]
[*][b]Danger[/b]: make exposure rise faster as the days pass, or at locations you pick.[/*]
[*][b]Harder than normal, if you want[/b]: with AllowFasterThanGame on, a setting below 1 makes exposure rise faster than normal, up to four times as fast.[/*]
[*][b]Real numbers on the bar[/b]: the Exposure bar shows its points (such as 62 / 100) and about how long until it's full at the current pace.[/*]
[*][b]Costs on the buttons[/b]: furniture menu buttons show how much exposure a search, open, pry or pick up will add, such as +25.[/*]
[*][b]Warnings[/b]: a notice and the game's alarm sound when exposure reaches 50, 75 and 90% of the bar. You can change the percents, and with Time Control the game can pause at one of them.[/*]
[*][b]Trip summary[/b]: once you're home, a notice shows the exposure the trip added from each source, plus what you brought home and what it's worth.[/*]
[/list]
Exposure only changes how fast the bar fills and what it shows. It adds nothing to your save and doesn't edit game files, so you can remove it at any time.

Works in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's Language setting.

[size=5]Known issues[/size]
[list]
[*]With a slowdown above 1, a small amount from searching can show as 0. The fraction isn't lost. It's added with the next search or loot.[/*]
[*]The time to full is an estimate in real time, so it changes with game speed and pauses.[/*]
[*]Pausing at a warning needs Time Control with TimeControlOnExpeditions on, because the game can't pause during an expedition by itself.[/*]
[*]No event in the current game adds exposure, so EventSlowdown does nothing for now.[/*]
[/list]

[center][img]https://sldb.core-directive.com/img/mods-banner.jpg[/img]
[size=4][url=https://www.nexusmods.com/survivallog/mods/73]Get Mod Manager[/url] to set up all your mods in game  |  [url=https://sldb.core-directive.com/en/]Open the Survival Log wiki[/url] for items, recipes and maps[/size][/center]

[size=5]Requirements[/size]
[list]
[*]Survival Log 1.2.24806. A game update can break it until the mod is updated.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]. Install it first.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.33.0 or newer. Exposure doesn't load without it. It shows the warning and trip summary notices as toasts, and it applies settings changed on the Mod Manager's Mods screen without a restart.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/47]Time Control[/url], with TimeControlOnExpeditions on, to pause the game at a warning.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]. With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.[/*]
[/list]

[size=5]Installation[/size]
[list=1]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i](if no other mods were installed before, start the game once so BepInEx finishes setup, then quit)[/i].[/*]
[*]Install Exiled's Toolkit the same way. Download its zip and extract it into the game folder.[/*]
[*]Download the zip from the Files tab.[/*]
[*]Extract it into the game folder (the folder with [font=Courier New]SurvivalLog.exe[/font]). The zip holds a BepInEx folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\Exposure.dll[/code][/*]
[/list]

[size=5]Uninstall[/size]
Delete [font=Courier New]Exposure.dll[/font] from the [font=Courier New]BepInEx\plugins[/font] folder.

[size=5]Configuration[/size]
To change settings, edit [font=Courier New]BepInEx\config\com.dev.survivallog.exposure.cfg[/font] while the game is closed, or do it in game on the Mod Manager's Mods screen, where changes take effect at once (see [url=https://github.com/AnExiledDev/SurvivalLog-Exposure/blob/main/CONFIG.md]CONFIG.md[/url] for every setting). Each world can keep its own Exposure and Danger settings (all but [font=Courier New]Locations[/font]). Pick them for a new world in Customizable Difficulty, or change them for the world you're playing on the Mods screen.
[list]
[*][font=Courier New]TimeSlowdown[/font] (default 1, the game's rate): how many times slower exposure from time rises.[/*]
[*][font=Courier New]RunningAddsExposure[/font] (default true): set to false so running adds no exposure on top of time.[/*]
[*][font=Courier New]LootSlowdown[/font] (default 1, the game's amount): exposure from searching, picking up, breaking in, events and throwing Molotovs or Stun Grenades is divided by this.[/*]
[*][font=Courier New]SearchSlowdown[/font], [font=Courier New]PickupSlowdown[/font], [font=Courier New]BreakInSlowdown[/font], [font=Courier New]EventSlowdown[/font] (default 0): a separate slowdown for each kind. 0 uses LootSlowdown.[/*]
[*][font=Courier New]Preset[/font] (default Custom): Default, Relaxed, Tourist or Hardcore replaces every other exposure and danger setting.[/*]
[*][font=Courier New]AllowFasterThanGame[/font] (default false): lets a setting below 1 make exposure rise faster than normal.[/*]
[*]Danger: [font=Courier New]StartMultiplier[/font], [font=Courier New]EndMultiplier[/font], [font=Courier New]RampDays[/font] and [font=Courier New]Locations[/font] make exposure rise faster by day or location.[/*]
[*]Meter: [font=Courier New]ShowNumbers[/font], [font=Courier New]ShowTimeToFull[/font] and [font=Courier New]ShowCosts[/font] (all on by default).[/*]
[*]Warnings: [font=Courier New]Thresholds[/font] (default 50,75,90), [font=Courier New]Toast[/font], [font=Courier New]Sound[/font] and [font=Courier New]PauseAt[/font] (default 0, off).[/*]
[*]Trip: [font=Courier New]ShowSummary[/font] (default on).[/*]
[/list]

[size=5]Feedback[/size]
Found a bug or have an idea? Come say hi in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord for Survival Log[/url], or post in this page's Posts tab. For bugs, please include [font=Courier New]BepInEx\LogOutput.log[/font].
To reach me directly, message [b]exiled.dev[/b] on Discord. You can find me in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord[/url] and the [url=https://discord.gg/MZGg4gQAUe]official Survival Log Discord[/url]. I'm also on X as [url=https://x.com/AnExiledDev]@AnExiledDev[/url]. My mods are on the [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam Workshop[/url] too.

[size=5]Source and license[/size]
Open source under MIT: [url=https://github.com/AnExiledDev/SurvivalLog-Exposure]github.com/AnExiledDev/SurvivalLog-Exposure[/url]

[line]
[size=5]简体中文[/size]

探索时还没逛完半张地图，暴露值就快满了？Exposure 会让暴露值涨得更慢，让你在被丧尸发现之前，能在外面待得更久、翻找更多地方。

新装时暴露值和原本一样。把 Preset 设为「Relaxed」或「Tourist」，或自己修改 TimeSlowdown 和 LootSlowdown，就能让暴露值涨得更慢。暴露值数字、行动消耗、提醒和探索总结一开始就能用。

[size=5]主要功能[/size]
[list]
[*][b]随时间上涨变慢[/b]：探索时随时间上涨的暴露值，按你设置的倍数变慢。[/*]
[*][b]跑步不额外增加[/b]：把 RunningAddsExposure 设为 false 后，跑步不会额外增加暴露值，跑和走的消耗一样。[/*]
[*][b]翻找和拾取变少[/b]：翻找、拾取、事件以及投掷燃烧瓶或震爆弹一次性增加的暴露值会除以你设置的倍数。投掷会让暴露值涨满时游戏会先询问，判断时按变慢后的量计算。[/*]
[*][b]零头不会丢[/b]：变慢后剩下的小数部分会保留下来，加到下一次里。[/*]
[*][b]只减缓上涨[/b]：所有降低暴露值的效果都保持原样。[/*]
[*][b]数值可调[/b]：每项设置都能在配置中修改，从原本的速度到慢 100 倍都可以，翻找、拾取、撬开和事件各有单独设置。[/*]
[*][b]预设[/b]：Default（原本的暴露值）、Relaxed（一半的暴露值，跑步不增加）、Tourist（五分之一的暴露值，跑步不增加）和 Hardcore（比原本快三分之一）。[/*]
[*][b]危险度[/b]：让暴露值随天数增加或在指定地点上涨更快。[/*]
[*][b]也可以比原本更难[/b]：开启 AllowFasterThanGame 后，低于 1 的数值会让暴露值比原本上涨更快，最快四倍速。[/*]
[*][b]暴露值显示数字[/b]：暴露值条显示具体点数（例如 62 / 100），以及按当前速度大约多久后涨满。[/*]
[*][b]行动前显示消耗[/b]：家具菜单的按钮上会显示翻找、开启、撬开或拾取会增加多少暴露值，例如 +25。[/*]
[*][b]提醒[/b]：暴露值达到上限的 50%、75% 和 90% 时显示通知并播放游戏的警报声。百分比可以修改，装了 Time Control 还能在其中一个百分比暂停游戏。[/*]
[*][b]探索总结[/b]：回到家后显示一条通知，列出这次探索中各来源增加的暴露值，以及带回家的物品和价值。[/*]
[/list]
Exposure 只改变暴露值上涨的快慢和显示方式，不会往存档里添加任何内容，也不会修改游戏文件，随时可以移除。

支持英文、中文、韩文、日文、俄文、法文和西班牙文。韩文、日文、俄文、法文和西班牙文是机器翻译，需要 Exiled's Toolkit 0.47.0 或更高版本（西班牙文需要 0.53.1）。游戏没有法语翻译包，想用法语请在 Toolkit 的「Language」设置中选择。

[size=5]已知问题[/size]
[list]
[*]慢速倍数大于 1 时，一次很小的翻找可能显示为增加 0，剩下的小数会在下一次一起加上。[/*]
[*]涨满时间是按现实时间估算的，会随游戏速度和暂停变化。[/*]
[*]在提醒时暂停需要安装 Time Control 并开启 TimeControlOnExpeditions，因为游戏本身在探索中无法暂停。[/*]
[*]目前游戏中没有会增加暴露值的事件，所以 EventSlowdown 暂时没有效果。[/*]
[/list]

[url=https://www.nexusmods.com/survivallog/mods/73]获取 Mod Manager[/url]，在游戏里设置所有模组。[url=https://sldb.core-directive.com/zh/]打开 Survival Log 维基[/url]，物品、配方、地图一查就有。

[size=5]前置要求[/size]
[list]
[*]Survival Log 1.2.24806。游戏更新后模组可能暂时失效，直到模组更新为止。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]，请先安装。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.33.0 或更新版本。没有它本模组不会加载。它把提醒和探索总结的通知以弹窗显示，并让在 Mod Manager 的「模组」界面改动的设置无需重启游戏即可生效。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/47]Time Control[/url]，开启 TimeControlOnExpeditions 后可以在提醒时暂停游戏。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]。装了它，可以在游戏里它的「模组」界面修改每项设置，并看到每项的说明，不用打开配置文件。[/*]
[/list]

[size=5]安装[/size]
[list=1]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i]（如果之前没有装过其他模组，先启动一次游戏，让 BepInEx 完成初始化，然后退出）[/i]。[/*]
[*]用同样的方式安装 Exiled's Toolkit，下载它的压缩包并解压到游戏目录。[/*]
[*]在「文件」页下载压缩包。[/*]
[*]把压缩包解压到游戏目录（[font=Courier New]SurvivalLog.exe[/font] 所在的文件夹）。压缩包里带有 BepInEx 文件夹，DLL 会自动放到正确位置。如果提示合并文件夹，选择合并。解压后应为：
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\Exposure.dll[/code][/*]
[/list]

[size=5]卸载[/size]
从 [font=Courier New]BepInEx\plugins[/font] 文件夹中删除 [font=Courier New]Exposure.dll[/font]。

[size=5]配置[/size]
如需修改设置，可以在游戏内 Mod Manager 的「模组」界面修改（改动立即生效），也可以在游戏关闭时编辑 [font=Courier New]BepInEx\config\com.dev.survivallog.exposure.cfg[/font]。配置文件中每项设置都有中文说明，完整说明见 [url=https://github.com/AnExiledDev/SurvivalLog-Exposure/blob/main/CONFIG.md]CONFIG.md[/url]（英文）。每个存档都可以有自己的 Exposure 和 Danger 设置（[font=Courier New]Locations[/font] 除外）：新存档可以在「自定义难度」里选，游戏中也可以在「模组」界面只为当前存档修改。
[list]
[*][font=Courier New]TimeSlowdown[/font]（默认 1，即原本的速度）：随时间上涨的暴露值慢几倍。[/*]
[*][font=Courier New]RunningAddsExposure[/font]（默认 true）：设为 false 后，跑步不会额外增加暴露值。[/*]
[*][font=Courier New]LootSlowdown[/font]（默认 1，即原本的量）：翻找、拾取、撬开、事件以及投掷燃烧瓶或震爆弹增加的暴露值会除以这个数。[/*]
[*][font=Courier New]SearchSlowdown[/font]、[font=Courier New]PickupSlowdown[/font]、[font=Courier New]BreakInSlowdown[/font]、[font=Courier New]EventSlowdown[/font]（默认 0）：每类单独的慢速倍数，0 表示使用 LootSlowdown。[/*]
[*][font=Courier New]Preset[/font]（默认 Custom）：选择 Default、Relaxed、Tourist 或 Hardcore 会替换其他所有暴露值和危险度设置。[/*]
[*][font=Courier New]AllowFasterThanGame[/font]（默认 false）：允许低于 1 的数值让暴露值比原本上涨更快。[/*]
[*]危险度：[font=Courier New]StartMultiplier[/font]、[font=Courier New]EndMultiplier[/font]、[font=Courier New]RampDays[/font] 和 [font=Courier New]Locations[/font] 让暴露值随天数或地点上涨更快。[/*]
[*]显示：[font=Courier New]ShowNumbers[/font]、[font=Courier New]ShowTimeToFull[/font] 和 [font=Courier New]ShowCosts[/font]（默认全部开启）。[/*]
[*]提醒：[font=Courier New]Thresholds[/font]（默认 50,75,90）、[font=Courier New]Toast[/font]、[font=Courier New]Sound[/font] 和 [font=Courier New]PauseAt[/font]（默认 0，关闭）。[/*]
[*]探索总结：[font=Courier New]ShowSummary[/font]（默认开启）。[/*]
[/list]

[size=5]反馈[/size]
发现 bug 或有好点子？欢迎来 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 打个招呼，或在本页的「Posts」标签里发帖。报告 bug 时，请附上 [font=Courier New]BepInEx\LogOutput.log[/font]。
想直接联系我，可以在 Discord 上给 [b]exiled.dev[/b] 发消息，我在 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 和 [url=https://discord.gg/MZGg4gQAUe]Survival Log 官方 Discord[/url] 里。也可以在 X 上找我：[url=https://x.com/AnExiledDev]@AnExiledDev[/url]。我的模组也发布在 [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam 创意工坊[/url]。

[size=5]源代码与许可[/size]
基于 MIT 许可开源：[url=https://github.com/AnExiledDev/SurvivalLog-Exposure]github.com/AnExiledDev/SurvivalLog-Exposure[/url]
