using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingPainting
{
    // Keep the shirt, hair ends and tail root on one mesh. The waist never
    // separates, even at the widest point of the opening swing.
    private static class KitchenParts
    {
        public static readonly Cut Cook = new("""
            M 838 1080 Q 845 1031 842 998 Q 839 952 804 757 L 743 864
            C 732 878 693 914 691 921 Q 680 928 659 901
            C 651 883 631 858 627 842 Q 621 823 613 738
            Q 591 744 581 726 Q 596 687 596 646 L 584 591
            Q 557 555 544 528 Q 542 519 552 515 L 551 483 L 557 465
            Q 551 433 575 437 Q 562 406 543 384 Q 512 350 437 341
            Q 436 329 445 331 Q 485 334 518 352 Q 421 259 333 231
            Q 321 199 343 185 Q 400 199 524 302 Q 493 234 470 211
            Q 470 185 490 192 Q 529 224 614 437 Q 620 417 630 422
            Q 634 451 655 476 L 660 525 L 650 569 C 649 621 673 699 705 768
            Q 730 725 745 678 Q 730 676 737 664 L 761 622 Q 752 615 766 605
            C 769 581 797 532 814 518
            Q 810 512 828 507 Q 832 491 867 504 L 882 505 L 882 494
            Q 858 498 847 487 Q 868 495 890 481 L 879 447
            C 862 448 839 460 825 447 L 780 395 Q 774 408 780 415
            Q 789 425 798 420 Q 788 429 767 413 C 767 432 777 455 800 455
            Q 781 458 766 424 Q 768 495 806 499 Q 805 512 781 497
            Q 750 469 750 407 C 755 485 776 534 788 514
            Q 781 546 750 474 Q 744 455 740 374 C 717 419 726 459 741 467
            Q 721 466 722 409 Q 722 376 744 342 Q 708 326 710 278
            C 692 340 729 346 735 338 Q 705 360 700 311 Q 686 242 721 190
            Q 655 191 649 137 Q 654 189 722 162 L 706 138 L 721 146
            Q 701 67 720 0 L 744 0 Q 770 46 796 60 L 795 43 Q 810 73 835 90
            Q 869 76 900 74 Q 908 22 930 10 Q 946 47 964 76 Q 983 78 1003 86
            Q 1014 55 1048 51 L 1060 59 Q 1083 14 1111 40
            Q 1165 52 1177 85 Q 1216 141 1235 314 Q 1227 248 1200 141
            Q 1198 204 1157 277 Q 1183 299 1190 328 Q 1181 367 1160 386
            Q 1171 334 1152 299 Q 1130 390 1144 436 L 1219 265
            Q 1217 310 1238 404 Q 1247 448 1219 533 Q 1281 516 1240 426
            C 1288 492 1294 574 1253 610 C 1309 688 1376 653 1348 584
            Q 1377 634 1347 667 Q 1278 675 1224 613
            Q 1245 663 1275 705 L 1331 756 Q 1341 783 1326 796
            L 1287 841 Q 1344 854 1344 922 Q 1406 905 1353 848
            Q 1373 844 1394 861 C 1391 824 1331 791 1347 727
            Q 1359 671 1414 616 Q 1423 602 1413 583 Q 1429 581 1438 601
            Q 1469 577 1526 557 Q 1565 530 1596 554 Q 1634 557 1662 576
            L 1640 578 Q 1714 596 1728 660 Q 1733 676 1727 689
            Q 1702 628 1645 647 Q 1671 658 1666 681 Q 1651 633 1598 673
            C 1570 697 1557 754 1577 784 Q 1656 707 1726 762
            Q 1674 725 1651 841 Q 1668 817 1692 813
            Q 1659 887 1716 954 Q 1737 991 1743 1080 Z

            M 1020 83 L 1038 72 L 1055 111 L 1023 98 Z
            M 1075 56 Q 1093 38 1105 41 Q 1087 43 1075 56 Z
            M 1178 113 Q 1197 195 1153 266 Q 1192 198 1178 113 Z
            M 1010 474 Q 1037 457 1032 419 Q 1035 492 1010 482
            L 1008 491 Q 1024 503 1043 505 L 1053 476
            Q 1035 445 1052 396 Q 1050 426 1060 445 L 1073 410
            L 1072 379 Q 1015 417 1010 474 Z
            M 995 457 L 1014 437 L 1008 470 L 1005 467 Z
            M 1214 932 L 1218 927 L 1230 940 L 1216 939 Z
            M 1222 919 L 1271 865 C 1293 876 1289 926 1266 934
            Q 1271 925 1265 918 Q 1268 939 1247 943 Q 1235 942 1222 919 Z
            M 1101 773 L 1131 773 Q 1132 830 1101 857 Z
            M 1106 877 Q 1158 878 1169 816 L 1176 811 L 1184 857 L 1154 902 L 1131 895 Z
            M 1147 765 L 1157 710 L 1174 806 L 1169 808 Z
            M 1203 828 L 1203 791 L 1213 805 Z
            M 1147 442 L 1178 368 Q 1171 449 1183 474 Q 1151 453 1147 442 Z
            M 1183 459 L 1217 310 Q 1256 459 1218 520 Q 1196 469 1208 343 L 1196 453 L 1201 515 Z
            M 1169 604 L 1191 624 L 1170 610 Z
            """, foreground: p => p.X > TailDivide(p.Y));
    }

    private static float TailDivide(float y) => 1338 + 58 * S(y, 733, 594);

    private Transform2D _cookHead, _cookElbow, _cookWrist, _earLeft, _earRight, _tailBase, _tailCurl;
    private Vector2 _cookShift;
    private float _ponytail, _fringe, _scallion;
    private Vector2 CookPose(Vector2 p)
    {
        float x = p.X, y = p.Y;
        Vector2 body = _cookShift * S(y, 1110, 473);
        if (x > 1230 && y > 521)
        {
            // Above the elbow the split lies in the transparent space between
            // the ponytail and the fox tail. Broaden it gradually at the hip.
            float hip = S(y, 806, 957);
            float divide = TailDivide(y);
            float wag = S(x, divide - 102 * hip, divide + 7 + 70 * hip);
            if (wag >= 1) return TailPose(p);
            if (wag > 0) return (p + body).Lerp(TailPose(p), wag);
        }
        if (x < 804 && (x < 608 || x < 672 && y > 368 || y > 553))
        {
            float arm = S(x, 798, 660) * S(y, 535, 656);
            if (x < 672) arm = 1;
            float bend = S(x, 739, 693) * S(y, 894, 763);
            Vector2 bone = p.Lerp(_cookElbow * p, bend);
            if (y < 638 && x < 686)
                bone += ((_cookWrist * p) - (_cookElbow * p)) * S(y, 640, 530);
            bone += V(1, -.45f) * (_scallion * S(y, 432, 180));
            return bone + body.Lerp(_cookShift * .69f, arm);
        }
        if (y < 231 && x > 697 && x < 1044)
        {
            float ears = S(y, 162, 26) * S(x, 690, 722) * S(x, 866, 810);
            float front = S(y, 204, 43) * S(x, 853, 917) * S(x, 1050, 996);
            p += (_earLeft * p - p) * ears + (_earRight * p - p) * front;
        }
        float hair = S(x, 1018, 1114);
        float tip = S(y, 927, 814) * S(Abs(x - 1075), 114, 52) * S(y, 768, 862);
        float wind = _ponytail * S(y, 106, 615) * hair * S(y, 759, 661);
        p += V(wind * (1 + .34f * S(x, 1155, 1254)) - _ponytail * .68f * tip,
            -.66f * wind * S(x, 1163, 1310) + .24f * tip * _fringe);
        p.X -= _fringe * S(x, 810, 750) * S(y, 312, 495) * S(y, 542, 516);
        float head = S(y, 524 + hair * 171, 396 + hair * 100);
        return (p + body).Lerp(_cookHead * p, head);
    }

    private Vector2 TailPose(Vector2 p)
    {
        var a = _tailBase * p;
        return p.Lerp(a.Lerp(_tailCurl * p, S(p.Y, 827, 633)), S(p.Y, 1078, 867))
               + _cookShift * S(p.Y, 1080, 752);
    }

    private void Kitchen(float t)
    {
        float turn = Exp(-2.49f * t) * Cos(t * 4.93f);
        float breath = Sin(1.71f * t - .59f);
        float listen = S(Sin(1.035f * t - 1.38f), .17f, 1);
        _cookShift = V(4 * Sin(.95f * t) - 19 * turn - 7 * listen, -4 - 4.3f * breath + 4 * listen);
        _cookHead = Tilt(V(918, 476), .014f * Sin(1.67f * t) + .048f - .105f * turn - .065f * listen,
            _cookShift + V(3 * Sin(t * .77f), -9 - 2 * breath + 3 * listen));
        float raise = -.167f * turn + .063f * listen + .021f * Sin(1.66f * t - .31f);
        _cookElbow = Tilt(V(686, 849), raise);
        _cookWrist = _cookElbow * Tilt(V(608, 568), -.143f * Exp(-2.13f * t) * Cos(5.56f * t - .22f)
            - .129f * listen + .035f * Sin(2.74f * t - .82f));
        _scallion = 12 * Exp(-1.72f * t) * Sin(8.4f * t) - 3.5f * Sin(2.83f * t - 1.2f);

        float flick = (t + 4.74f) % 5.24f - .26f;
        float twitch = Sin(23 * flick) * Exp(-19 * flick * flick);
        _earLeft = Tilt(V(779, 133), .14f * twitch + .045f * Sin(2.26f * t));
        _earRight = Tilt(V(969, 191), -.161f * twitch + .048f * Sin(2.26f * t - .5f) + .068f * turn);
        _ponytail = 53 * Exp(-1.78f * t) * Cos(t * 4.97f - .68f) + 11 * Sin(2.18f * t) + 12 * listen;
        _fringe = 6 * Sin(2.57f * t + .44f) - 14 * turn;
        float wag = Sin(2.05f * t - .9f);
        _tailBase = Tilt(V(1300, 975), -.126f - .15f * wag + .163f * turn);
        _tailCurl = _tailBase * Tilt(V(1420, 811), -.149f * Sin(2.05f * t - 1.89f) + .068f * Sin(3.8f * t));

        DriftingLight(t, 44, new Color(1, .971f, .78f, .85f), -13, 31, 3.4f, 20);
        var pot = V(469 + Sin(.74f * t) * 3.5f + 23 * Exp(-1.9f * t), 685 + 2.7f * Cos(.68f * t));
        for (int i = 0; i < 11; i++)
        {
            float age = Fraction(t * (.74f + .58f * Random01(i)) + Random01(i + 73));
            float z = Random01(i + 211);
            float x = 185 * Random01(i + 35) - 92;
            var p = pot + V(x, -1 + (z - .5f) * 11 - 8 * age);
            float r = (2 + 6 * z) * S(age, 0, .73f);
            float a = S(age, 1, .74f);
            Oval(p, V(r, r * .78f), new(1, .86f, .54f, .22f * a), new(1, .96f, .76f, .74f * a));
            Glow(p + V(-r * .32f, -r * .4f), r * .48f, new(White, a));
        }
        KitchenParts.Cook.Draw(this, CookPose);
        float blink = Blink(t, 4.98f, .59f) + Blink(t, 9.96f, 4.08f, 1.15f);
        Eye(_cookHead, KitchenLeft, blink, V(803, 313), new("dcc0b0"), new("d9b6ab"), new("201212"));
        Eye(_cookHead, KitchenRight, blink, V(915, 329), new("ddc1b4"), new("e5b6a8"), new("211416"));
        Glow(CookPose(V(888, 642)), 13, new(1, .95f, .69f, .47f * S(Sin(t * 1.91f), .61f, .99f)));
        DriftingLight(t, 15, new Color(1, .949f, .79f, .85f), -32, 63, 7f, 484);
    }
}
