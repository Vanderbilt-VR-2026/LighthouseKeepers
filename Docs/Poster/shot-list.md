# Poster capture shot list

Source checkpoint: 9db0a8b6 (Sprint 5, Survival). All renders are staged desktop Editor images, not Quest screenshots. The original runtime scene is not saved. Capture shaders, lighting and quality are Editor-only.

Lens and light positions use Unity world metres. Eight-bit PNG after HDR/ACES; actual render sizes and supersampling are in the capture log. Interior shots target 2560×1440; verticality 1440×2560; hero 5120×2160. Higher-resolution print masters are captured after composition selection.

| Shot | Kind | Camera position | Camera Euler | Target PNG | Focal / focus / f-number | EV | SS |
|---|---|---|---|---|---|---|---|
| 01-hero-a | Hero | (29.0000, 2.8000, -31.0000) | (354.2232, 307.0928, 0.0000) | 5120×2160 | 50 mm / 46.57 m / f3.5 | 0.3 | 1 |
| 01-hero-b | Hero | (35.0000, 3.5000, -23.0000) | (355.0847, 296.0753, 0.0000) | 5120×2160 | 50 mm / 46.52 m / f3.5 | 0.3 | 1 |
| 01-hero-c | Hero | (24.0000, 4.0000, -36.0000) | (355.5077, 315.0000, 0.0000) | 5120×2160 | 50 mm / 46.63 m / f3.5 | 0.3 | 1 |
| 02-beacon | Beacon | (-2.8000, 11.6500, 0.9500) | (19.1024, 228.2397, 0.0000) | 2560×1440 | 50 mm / 1.99 m / f4 | 0.45 | 2 |
| 03-pipe | Pipe | (2.9000, 1.9000, -1.4000) | (47.2859, 49.0856, 0.0000) | 2560×1440 | 50 mm / 1.17 m / f5.6 | 0.45 | 2 |
| 04-generator-a | Generator | (0.0500, 4.8500, 0.7000) | (12.0736, 24.4655, 0.0000) | 2560×1440 | 50 mm / 2.25 m / f4 | 0.45 | 2 |
| 04-generator-b | Generator | (2.4000, 4.8000, 1.2500) | (8.9578, 315.9392, 0.0000) | 2560×1440 | 50 mm / 2.18 m / f4 | 0.45 | 2 |
| 04-generator-c | Generator | (0.6500, 4.6200, 1.1000) | (6.2250, 26.3654, 0.0000) | 2560×1440 | 50 mm / 1.29 m / f4 | 0.45 | 2 |
| 05-radio | Radio | (0.4500, 11.4300, 0.9500) | (11.6702, 321.7098, 0.0000) | 2560×1440 | 50 mm / 1.24 m / f4 | 0.45 | 2 |
| 06-crew-a | Crew | (-1.7500, 4.6000, 0.2500) | (3.7083, 40.3999, 0.0000) | 2560×1440 | 50 mm / 3.09 m / f4 | 0.45 | 2 |
| 06-crew-b | Crew | (2.8000, 4.8000, 0.8000) | (7.0807, 306.1582, 0.0000) | 2560×1440 | 50 mm / 3.24 m / f4 | 0.45 | 2 |
| 06-crew-c | Crew | (-1.7000, 4.1000, 1.0000) | (353.8415, 52.3058, 0.0000) | 2560×1440 | 50 mm / 2.80 m / f4 | 0.45 | 2 |
| 07-verticality | Verticality | (-1.6500, 10.4000, 1.1500) | (64.6060, 184.8991, 0.0000) | 1440×2560 | 50 mm / 5.00 m / f4 | 0.55 | 2 |
| 08-house | House | (-1.7000, 1.7000, -6.9000) | (23.7694, 229.7636, 0.0000) | 2560×1440 | 50 mm / 1.54 m / f4 | 0.45 | 2 |

## 01-hero-a

```json
{
    "shotName": "01-hero-a",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 0,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": 29.0,
        "y": 2.799999952316284,
        "z": -31.0
    },
    "cameraRotation": {
        "x": 354.2232360839844,
        "y": 307.09283447265627,
        "z": -2.1453288923112269e-7
    },
    "focalLength": 50.0,
    "fieldOfView": 32.0,
    "focusDistance": 46.570804595947269,
    "aperture": 3.5,
    "postExposureOverride": 0.30000001192092898,
    "dofEnabled": false,
    "hideHighlights": true,
    "resolution": {
        "x": 5120,
        "y": 2160
    },
    "supersample": 1,
    "avatarPoses": [],
    "keyPosition": {
        "x": -5.599999904632568,
        "y": 11.399999618530274,
        "z": -0.6499999761581421
    },
    "keyTarget": {
        "x": -5.0,
        "y": 10.0,
        "z": 0.0
    },
    "rimPosition": {
        "x": -3.9000000953674318,
        "y": 11.100000381469727,
        "z": 0.5
    },
    "keyIntensity": 18.0,
    "rimIntensity": 4.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 01-hero-b

```json
{
    "shotName": "01-hero-b",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 0,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": 35.0,
        "y": 3.5,
        "z": -23.0
    },
    "cameraRotation": {
        "x": 355.0846862792969,
        "y": 296.0753479003906,
        "z": 2.142312496289378e-7
    },
    "focalLength": 50.0,
    "fieldOfView": 32.0,
    "focusDistance": 46.51676940917969,
    "aperture": 3.5,
    "postExposureOverride": 0.30000001192092898,
    "dofEnabled": false,
    "hideHighlights": true,
    "resolution": {
        "x": 5120,
        "y": 2160
    },
    "supersample": 1,
    "avatarPoses": [],
    "keyPosition": {
        "x": -5.599999904632568,
        "y": 10.799999237060547,
        "z": -0.6499999761581421
    },
    "keyTarget": {
        "x": -5.0,
        "y": 9.399999618530274,
        "z": 0.0
    },
    "rimPosition": {
        "x": -3.9000000953674318,
        "y": 10.5,
        "z": 0.5
    },
    "keyIntensity": 18.0,
    "rimIntensity": 4.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 01-hero-c

```json
{
    "shotName": "01-hero-c",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 0,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": 24.0,
        "y": 4.0,
        "z": -36.0
    },
    "cameraRotation": {
        "x": 355.5076599121094,
        "y": 315.0,
        "z": 1.0705058883786478e-7
    },
    "focalLength": 50.0,
    "fieldOfView": 32.0,
    "focusDistance": 46.62842559814453,
    "aperture": 3.5,
    "postExposureOverride": 0.30000001192092898,
    "dofEnabled": false,
    "hideHighlights": true,
    "resolution": {
        "x": 5120,
        "y": 2160
    },
    "supersample": 1,
    "avatarPoses": [],
    "keyPosition": {
        "x": -5.599999904632568,
        "y": 11.5,
        "z": -0.6499999761581421
    },
    "keyTarget": {
        "x": -5.0,
        "y": 10.100000381469727,
        "z": 0.0
    },
    "rimPosition": {
        "x": -3.9000000953674318,
        "y": 11.200000762939454,
        "z": 0.5
    },
    "keyIntensity": 18.0,
    "rimIntensity": 4.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 02-beacon

```json
{
    "shotName": "02-beacon",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 1,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": -2.799999952316284,
        "y": 11.649999618530274,
        "z": 0.949999988079071
    },
    "cameraRotation": {
        "x": 19.102401733398439,
        "y": 228.2397003173828,
        "z": -0.000001355289214188815
    },
    "focalLength": 50.0,
    "fieldOfView": 66.0,
    "focusDistance": 1.9862022399902344,
    "aperture": 4.0,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": -3.119999885559082,
                "y": 9.899999618530274,
                "z": 0.18000000715255738
            },
            "headEuler": {
                "x": 0.0,
                "y": -90.0,
                "z": 0.0
            },
            "leftHand": {
                "x": -3.7899999618530275,
                "y": 11.1899995803833,
                "z": 0.3399999737739563
            },
            "rightHand": {
                "x": -3.7899999618530275,
                "y": 11.1899995803833,
                "z": -0.06000003218650818
            },
            "leftEuler": {
                "x": 10.0,
                "y": 180.0,
                "z": 90.0
            },
            "rightEuler": {
                "x": -10.0,
                "y": 0.0,
                "z": -90.0
            },
            "pose": "WrapGrip",
            "propInHand": "Beacon"
        }
    ],
    "keyPosition": {
        "x": -2.5999999046325685,
        "y": 12.199999809265137,
        "z": 0.0
    },
    "keyTarget": {
        "x": -4.199999809265137,
        "y": 11.0,
        "z": -0.30000001192092898
    },
    "rimPosition": {
        "x": -3.5999999046325685,
        "y": 11.800000190734864,
        "z": -0.8999999761581421
    },
    "keyIntensity": 10.0,
    "rimIntensity": 4.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 03-pipe

```json
{
    "shotName": "03-pipe",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 2,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.47999998927116396,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": 2.9000000953674318,
        "y": 1.899999976158142,
        "z": -1.399999976158142
    },
    "cameraRotation": {
        "x": 47.285888671875,
        "y": 49.08561325073242,
        "z": -0.0000025172414552798729
    },
    "focalLength": 50.0,
    "fieldOfView": 68.0,
    "focusDistance": 1.1704699993133546,
    "aperture": 5.599999904632568,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": 2.8729190826416017,
                "y": 0.0,
                "z": -1.0529714822769166
            },
            "headEuler": {
                "x": 0.0,
                "y": 90.0,
                "z": 0.0
            },
            "leftHand": {
                "x": 3.5129189491271974,
                "y": 0.9529999494552612,
                "z": -0.5029715299606323
            },
            "rightHand": {
                "x": 3.5330286026000978,
                "y": 1.1050000190734864,
                "z": -0.8842020034790039
            },
            "leftEuler": {
                "x": 80.0,
                "y": 90.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": -0.0000012150468364779954,
                "y": 147.74949645996095,
                "z": 2.3618119371349167e-7
            },
            "pose": "WrapGrip",
            "propInHand": "Pipe"
        }
    ],
    "keyPosition": {
        "x": 3.0,
        "y": 1.7999999523162842,
        "z": -1.399999976158142
    },
    "keyTarget": {
        "x": 3.6700000762939455,
        "y": 1.0299999713897706,
        "z": -0.8500000238418579
    },
    "rimPosition": {
        "x": 3.700000047683716,
        "y": 1.899999976158142,
        "z": 0.30000001192092898
    },
    "keyIntensity": 6.0,
    "rimIntensity": 2.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 04-generator-a

```json
{
    "shotName": "04-generator-a",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 3,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": false,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": 0.05000000074505806,
        "y": 4.849999904632568,
        "z": 0.699999988079071
    },
    "cameraRotation": {
        "x": 12.073593139648438,
        "y": 24.465534210205079,
        "z": 0.0
    },
    "focalLength": 50.0,
    "fieldOfView": 53.0,
    "focusDistance": 2.246997833251953,
    "aperture": 4.0,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": 1.0499999523162842,
                "y": 3.299999952316284,
                "z": 1.2999999523162842
            },
            "headEuler": {
                "x": 0.0,
                "y": 10.0,
                "z": 0.0
            },
            "leftHand": {
                "x": 0.883804976940155,
                "y": 4.230000019073486,
                "z": 1.9225233793258668
            },
            "rightHand": {
                "x": 1.183804988861084,
                "y": 4.480000019073486,
                "z": 2.0225234031677248
            },
            "leftEuler": {
                "x": 80.0,
                "y": 0.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 0.0,
                "y": 15.000007629394532,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "Generator"
        }
    ],
    "keyPosition": {
        "x": 0.699999988079071,
        "y": 4.900000095367432,
        "z": 1.600000023841858
    },
    "keyTarget": {
        "x": 0.9599999785423279,
        "y": 4.380000114440918,
        "z": 2.700000047683716
    },
    "rimPosition": {
        "x": -0.4000000059604645,
        "y": 5.5,
        "z": 3.0999999046325685
    },
    "keyIntensity": 13.0,
    "rimIntensity": 3.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 04-generator-b

```json
{
    "shotName": "04-generator-b",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 3,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": false,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": 2.4000000953674318,
        "y": 4.800000190734863,
        "z": 1.25
    },
    "cameraRotation": {
        "x": 8.957765579223633,
        "y": 315.9391784667969,
        "z": 0.0
    },
    "focalLength": 50.0,
    "fieldOfView": 57.0,
    "focusDistance": 2.183598041534424,
    "aperture": 4.0,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": 1.0499999523162842,
                "y": 3.299999952316284,
                "z": 1.2999999523162842
            },
            "headEuler": {
                "x": 0.0,
                "y": 10.0,
                "z": 0.0
            },
            "leftHand": {
                "x": 0.883804976940155,
                "y": 4.230000019073486,
                "z": 1.9225233793258668
            },
            "rightHand": {
                "x": 1.183804988861084,
                "y": 4.480000019073486,
                "z": 2.0225234031677248
            },
            "leftEuler": {
                "x": 80.0,
                "y": 0.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 0.0,
                "y": 15.000007629394532,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "Generator"
        }
    ],
    "keyPosition": {
        "x": 0.699999988079071,
        "y": 4.900000095367432,
        "z": 1.600000023841858
    },
    "keyTarget": {
        "x": 0.8999999761581421,
        "y": 4.460000038146973,
        "z": 2.799999952316284
    },
    "rimPosition": {
        "x": -0.4000000059604645,
        "y": 5.5,
        "z": 3.0999999046325685
    },
    "keyIntensity": 13.0,
    "rimIntensity": 3.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 04-generator-c

```json
{
    "shotName": "04-generator-c",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 3,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": false,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": 0.6499999761581421,
        "y": 4.619999885559082,
        "z": 1.100000023841858
    },
    "cameraRotation": {
        "x": 6.224968910217285,
        "y": 26.36541748046875,
        "z": -1.0735468691791539e-7
    },
    "focalLength": 50.0,
    "fieldOfView": 64.0,
    "focusDistance": 1.2911235094070435,
    "aperture": 4.0,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": 1.0499999523162842,
                "y": 3.299999952316284,
                "z": 1.2999999523162842
            },
            "headEuler": {
                "x": 0.0,
                "y": 10.0,
                "z": 0.0
            },
            "leftHand": {
                "x": 0.883804976940155,
                "y": 4.230000019073486,
                "z": 1.9225233793258668
            },
            "rightHand": {
                "x": 1.183804988861084,
                "y": 4.480000019073486,
                "z": 2.0225234031677248
            },
            "leftEuler": {
                "x": 80.0,
                "y": 0.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 0.0,
                "y": 15.000007629394532,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "Generator"
        }
    ],
    "keyPosition": {
        "x": 0.699999988079071,
        "y": 4.900000095367432,
        "z": 1.600000023841858
    },
    "keyTarget": {
        "x": 1.2200000286102296,
        "y": 4.480000019073486,
        "z": 2.25
    },
    "rimPosition": {
        "x": -0.4000000059604645,
        "y": 5.5,
        "z": 3.0999999046325685
    },
    "keyIntensity": 13.0,
    "rimIntensity": 3.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 05-radio

```json
{
    "shotName": "05-radio",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 4,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": 0.44999998807907107,
        "y": 11.430000305175782,
        "z": 0.949999988079071
    },
    "cameraRotation": {
        "x": 11.670223236083985,
        "y": 321.7098388671875,
        "z": 0.0
    },
    "focalLength": 50.0,
    "fieldOfView": 62.0,
    "focusDistance": 1.2359206676483155,
    "aperture": 4.0,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": -0.7200000286102295,
                "y": 9.899999618530274,
                "z": 0.9100000262260437
            },
            "headEuler": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "leftHand": {
                "x": -0.949999988079071,
                "y": 10.9399995803833,
                "z": 1.6200000047683716
            },
            "rightHand": {
                "x": -0.15000003576278687,
                "y": 11.038999557495118,
                "z": 1.7660000324249268
            },
            "leftEuler": {
                "x": 90.0,
                "y": 0.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 0.0,
                "y": 0.0,
                "z": 25.0
            },
            "pose": "WrapGrip",
            "propInHand": "Radio"
        }
    ],
    "keyPosition": {
        "x": -0.20000000298023225,
        "y": 11.800000190734864,
        "z": 0.75
    },
    "keyTarget": {
        "x": -0.30000001192092898,
        "y": 11.180000305175782,
        "z": 1.899999976158142
    },
    "rimPosition": {
        "x": 0.800000011920929,
        "y": 11.899999618530274,
        "z": 2.4000000953674318
    },
    "keyIntensity": 8.0,
    "rimIntensity": 4.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 06-crew-a

```json
{
    "shotName": "06-crew-a",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 5,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": -1.75,
        "y": 4.599999904632568,
        "z": 0.25
    },
    "cameraRotation": {
        "x": 3.708256244659424,
        "y": 40.399898529052737,
        "z": -1.0694562035951094e-7
    },
    "focalLength": 50.0,
    "fieldOfView": 58.0,
    "focusDistance": 3.0923290252685549,
    "aperture": 4.0,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": 0.949999988079071,
                "y": 3.299999952316284,
                "z": 1.7000000476837159
            },
            "headEuler": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "leftHand": {
                "x": 1.600000023841858,
                "y": 4.550000190734863,
                "z": 2.299999952316284
            },
            "rightHand": {
                "x": 1.2407450675964356,
                "y": 4.480000019073486,
                "z": 2.235027313232422
            },
            "leftEuler": {
                "x": 70.0,
                "y": 0.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 70.0,
                "y": 0.0,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "starter T-handle"
        },
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": -0.36000001430511477,
                "y": 3.299999952316284,
                "z": 2.0
            },
            "headEuler": {
                "x": 0.0,
                "y": 35.0,
                "z": 0.0
            },
            "leftHand": {
                "x": -0.3499999940395355,
                "y": 4.199999809265137,
                "z": 2.4000000953674318
            },
            "rightHand": {
                "x": 0.3499999940395355,
                "y": 4.400000095367432,
                "z": 2.4000000953674318
            },
            "leftEuler": {
                "x": 70.0,
                "y": 35.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 70.0,
                "y": 35.0,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "start-assist lever"
        }
    ],
    "keyPosition": {
        "x": 1.7000000476837159,
        "y": 5.599999904632568,
        "z": 1.149999976158142
    },
    "keyTarget": {
        "x": 0.25,
        "y": 4.400000095367432,
        "z": 2.5999999046325685
    },
    "rimPosition": {
        "x": -0.699999988079071,
        "y": 5.300000190734863,
        "z": 3.3499999046325685
    },
    "keyIntensity": 35.0,
    "rimIntensity": 4.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 06-crew-b

```json
{
    "shotName": "06-crew-b",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 5,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": 2.799999952316284,
        "y": 4.800000190734863,
        "z": 0.800000011920929
    },
    "cameraRotation": {
        "x": 7.0806732177734379,
        "y": 306.158203125,
        "z": -2.1508374459244806e-7
    },
    "focalLength": 50.0,
    "fieldOfView": 60.0,
    "focusDistance": 3.2449960708618166,
    "aperture": 4.0,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": 0.949999988079071,
                "y": 3.299999952316284,
                "z": 1.7000000476837159
            },
            "headEuler": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "leftHand": {
                "x": 1.600000023841858,
                "y": 4.550000190734863,
                "z": 2.299999952316284
            },
            "rightHand": {
                "x": 1.2407450675964356,
                "y": 4.480000019073486,
                "z": 2.235027313232422
            },
            "leftEuler": {
                "x": 70.0,
                "y": 0.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 70.0,
                "y": 0.0,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "starter T-handle"
        },
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": -0.36000001430511477,
                "y": 3.299999952316284,
                "z": 2.0
            },
            "headEuler": {
                "x": 0.0,
                "y": 35.0,
                "z": 0.0
            },
            "leftHand": {
                "x": -0.3499999940395355,
                "y": 4.199999809265137,
                "z": 2.4000000953674318
            },
            "rightHand": {
                "x": 0.3499999940395355,
                "y": 4.400000095367432,
                "z": 2.4000000953674318
            },
            "leftEuler": {
                "x": 70.0,
                "y": 35.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 70.0,
                "y": 35.0,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "start-assist lever"
        }
    ],
    "keyPosition": {
        "x": 1.7000000476837159,
        "y": 5.599999904632568,
        "z": 1.149999976158142
    },
    "keyTarget": {
        "x": 0.20000000298023225,
        "y": 4.400000095367432,
        "z": 2.700000047683716
    },
    "rimPosition": {
        "x": -0.699999988079071,
        "y": 5.300000190734863,
        "z": 3.3499999046325685
    },
    "keyIntensity": 35.0,
    "rimIntensity": 4.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 06-crew-c

```json
{
    "shotName": "06-crew-c",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 5,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": -1.7000000476837159,
        "y": 4.099999904632568,
        "z": 1.0
    },
    "cameraRotation": {
        "x": 353.8414611816406,
        "y": 52.30575942993164,
        "z": 0.0
    },
    "focalLength": 50.0,
    "fieldOfView": 60.0,
    "focusDistance": 2.796426296234131,
    "aperture": 4.0,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": 0.949999988079071,
                "y": 3.299999952316284,
                "z": 1.7000000476837159
            },
            "headEuler": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "leftHand": {
                "x": 1.600000023841858,
                "y": 4.550000190734863,
                "z": 2.299999952316284
            },
            "rightHand": {
                "x": 1.2407450675964356,
                "y": 4.480000019073486,
                "z": 2.235027313232422
            },
            "leftEuler": {
                "x": 70.0,
                "y": 0.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 70.0,
                "y": 0.0,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "starter T-handle"
        },
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": -0.36000001430511477,
                "y": 3.299999952316284,
                "z": 2.0
            },
            "headEuler": {
                "x": 0.0,
                "y": 35.0,
                "z": 0.0
            },
            "leftHand": {
                "x": -0.3499999940395355,
                "y": 4.199999809265137,
                "z": 2.4000000953674318
            },
            "rightHand": {
                "x": 0.3499999940395355,
                "y": 4.400000095367432,
                "z": 2.4000000953674318
            },
            "leftEuler": {
                "x": 70.0,
                "y": 35.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 70.0,
                "y": 35.0,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "start-assist lever"
        }
    ],
    "keyPosition": {
        "x": 1.7000000476837159,
        "y": 5.599999904632568,
        "z": 1.149999976158142
    },
    "keyTarget": {
        "x": 0.5,
        "y": 4.400000095367432,
        "z": 2.700000047683716
    },
    "rimPosition": {
        "x": -0.699999988079071,
        "y": 5.300000190734863,
        "z": 3.3499999046325685
    },
    "keyIntensity": 35.0,
    "rimIntensity": 4.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 07-verticality

```json
{
    "shotName": "07-verticality",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 6,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": -1.649999976158142,
        "y": 10.399999618530274,
        "z": 1.149999976158142
    },
    "cameraRotation": {
        "x": 64.60596466064453,
        "y": 184.89907836914063,
        "z": -4.977214871360047e-7
    },
    "focalLength": 50.0,
    "fieldOfView": 82.0,
    "focusDistance": 5.0,
    "aperture": 4.0,
    "postExposureOverride": 0.550000011920929,
    "dofEnabled": false,
    "hideHighlights": true,
    "resolution": {
        "x": 1440,
        "y": 2560
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": -1.2999999523162842,
                "y": 7.349999904632568,
                "z": 0.20000000298023225
            },
            "headEuler": {
                "x": 0.0,
                "y": 180.0,
                "z": 0.0
            },
            "leftHand": {
                "x": -1.5499999523162842,
                "y": 8.399999618530274,
                "z": 0.20000000298023225
            },
            "rightHand": {
                "x": -1.0,
                "y": 8.449999809265137,
                "z": 0.10000000149011612
            },
            "leftEuler": {
                "x": 70.0,
                "y": 180.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 70.0,
                "y": 180.0,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "Verticality"
        }
    ],
    "keyPosition": {
        "x": -1.649999976158142,
        "y": 10.59999942779541,
        "z": 1.149999976158142
    },
    "keyTarget": {
        "x": -1.7999999523162842,
        "y": 6.699999809265137,
        "z": -0.6000000238418579
    },
    "rimPosition": {
        "x": -1.899999976158142,
        "y": 5.5,
        "z": -1.2999999523162842
    },
    "keyIntensity": 18.0,
    "rimIntensity": 5.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```


## 08-house

```json
{
    "shotName": "08-house",
    "scene": "Assets/Scenes/Lab/LK_Lab_Environment.unity",
    "kind": 7,
    "night": 3,
    "stormStage": 4,
    "floodLevel": 0.0,
    "powerState": true,
    "timeOfDay": "storm night",
    "cameraPosition": {
        "x": -1.7000000476837159,
        "y": 1.7000000476837159,
        "z": -6.900000095367432
    },
    "cameraRotation": {
        "x": 23.769426345825197,
        "y": 229.76364135742188,
        "z": 0.0
    },
    "focalLength": 50.0,
    "fieldOfView": 60.0,
    "focusDistance": 1.540162444114685,
    "aperture": 4.0,
    "postExposureOverride": 0.44999998807907107,
    "dofEnabled": true,
    "hideHighlights": true,
    "resolution": {
        "x": 2560,
        "y": 1440
    },
    "supersample": 2,
    "avatarPoses": [
        {
            "avatar": "PF_CompanionKeeper",
            "position": {
                "x": -2.5999999046325685,
                "y": 0.0,
                "z": -6.880000114440918
            },
            "headEuler": {
                "x": 0.0,
                "y": 180.0,
                "z": 0.0
            },
            "leftHand": {
                "x": -3.0999999046325685,
                "y": 0.9399999976158142,
                "z": -7.75
            },
            "rightHand": {
                "x": -2.8499999046325685,
                "y": 1.0199999809265137,
                "z": -7.699999809265137
            },
            "leftEuler": {
                "x": 60.0,
                "y": 180.0,
                "z": 0.0
            },
            "rightEuler": {
                "x": 80.0,
                "y": 180.0,
                "z": 0.0
            },
            "pose": "WrapGrip",
            "propInHand": "House"
        }
    ],
    "keyPosition": {
        "x": -2.4000000953674318,
        "y": 1.649999976158142,
        "z": -7.800000190734863
    },
    "keyTarget": {
        "x": -3.049999952316284,
        "y": 0.9599999785423279,
        "z": -8.0
    },
    "rimPosition": {
        "x": -3.4000000953674318,
        "y": 2.0,
        "z": -9.199999809265137
    },
    "keyIntensity": 5.0,
    "rimIntensity": 4.0,
    "keyColor": {
        "r": 1.0,
        "g": 0.6499999761581421,
        "b": 0.3400000035762787,
        "a": 1.0
    },
    "notes": "Staged in-engine capture, desktop-only lighting and post. Not Quest appearance or co-op transport evidence."
}
```
