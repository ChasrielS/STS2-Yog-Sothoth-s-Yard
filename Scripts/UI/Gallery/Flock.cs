using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingPainting
{
    private static class WinterParts
    {
        public static readonly Cut Profile = new("""
            M 1136 1080 L 1140 1005 Q 1160 944 1190 954 L 1214 957 Q 1204 881 1210 823
            L 1203 856 Q 1172 856 1189 820 L 1167 838 Q 1182 797 1212 770 Q 1199 751 1227 749
            Q 1251 714 1283 687 Q 1274 657 1370 577 L 1408 529
            L 1362 459 Q 1355 479 1320 493 Q 1285 513 1276 478
            Q 1272 469 1258 459 L 1256 450 Q 1236 449 1236 433 L 1211 415
            Q 1204 409 1213 403 Q 1239 375 1220 355 L 1207 364 L 1215 355
            L 1186 346 Q 1197 378 1212 390 Q 1163 377 1144 344 Q 1141 383 1175 404
            Q 1183 411 1188 405 Q 1184 427 1134 369 Q 1146 460 1182 453
            Q 1168 469 1129 420 Q 1095 379 1101 294 Q 1076 361 1086 406
            Q 1096 457 1112 447 Q 1095 468 1078 390 Q 1066 278 1167 138
            C 1111 173 1024 272 1065 322 C 1019 288 1094 146 1203 102
            Q 1154 98 1199 77 Q 1240 52 1306 48 L 1368 40 L 1366 24 L 1392 0
            L 1418 0 L 1397 23 L 1407 46 L 1425 50 Q 1433 27 1457 29 L 1441 0
            L 1634 0 Q 1712 71 1739 139 Q 1763 231 1719 201 L 1720 196
            Q 1755 224 1735 143 Q 1715 90 1668 55 Q 1706 117 1717 232
            L 1695 206 L 1711 396 Q 1734 484 1759 536 L 1745 530
            L 1712 439 L 1734 576 Q 1752 530 1794 534 Q 1786 431 1872 429
            L 1838 370 L 1870 376 Q 1886 333 1920 356 L 1920 1080 Z

            M 1167 159 Q 1137 191 1118 227 L 1162 162 Z
            M 1199 102 Q 1145 119 1103 179 Q 1141 146 1168 139 Z
            M 1204 100 Q 1191 99 1187 92 Q 1216 55 1298 50 Q 1241 64 1204 100 Z
            M 1662 505 Q 1646 618 1657 736 Q 1686 718 1697 722 L 1697 703
            Q 1646 701 1693 652 L 1686 591 Z
            """, 24);
        public static readonly Cut Locks = new("""
            M 1273 461 Q 1154 623 943 698 Q 973 698 1033 671
            Q 973 698 882 781 L 925 824 Q 977 764 1013 733
            Q 997 760 948 819 Q 957 819 953 845 L 980 875 L 1025 837 L 1001 890 L 1009 896
            Q 1096 790 1229 679 L 1211 762 Q 1227 721 1298 678
            L 1414 598 L 1429 427 L 1361 453 Z
            M 1271 482 L 1240 527 L 1277 485 Z
            M 972 799 Q 1047 703 1157 620 Q 1106 698 972 799 Z
            M 1023 862 L 1102 773 L 1146 747 Z
            """, 21);
        public static readonly Cut Ends = new("""
            M 685 1080 Q 724 925 832 813 L 855 846 Q 743 934 691 1080 Z
            M 749 1080 Q 804 957 859 846 L 877 873 L 871 892 L 781 1080 Z
            M 801 1080 Q 820 1002 899 901 L 948 951 Q 902 1015 888 1080 Z
            """, 20);
        public static readonly Cut Grip = new("""
            M 586 543 C 580 483 669 473 679 542 L 927 826 Q 962 812 950 846 L 976 878
            Q 979 874 990 888 Q 1015 909 1088 938 Q 1107 964 1114 985
            Q 1120 976 1149 984 L 1169 985 Q 1184 1040 1170 1080
            L 1049 1080 L 1039 1065 Q 1010 1073 1002 1048
            Q 971 1052 974 1026 Q 954 1021 954 1000 Q 921 993 939 972
            Q 944 963 967 963 L 900 897 Q 868 911 876 872 L 632 590 L 628 584
            Q 594 583 586 543 Z
            M 663 546 C 671 501 604 487 600 534 Q 598 563 635 570 Q 649 551 663 546 Z
            """, 20);
    }

    private Transform2D _snowFace, _hand;
    private Vector2 _snowShift;
    private float _wind, _gustFront;
    private Vector2 ProfilePose(Vector2 p)
    {
        float x = p.X, y = p.Y;
        float head = S(y, 674, 409);
        Vector2 q = p + _snowShift * S(y, 1064, 607);
        q = q.Lerp(_snowFace * p, head);
        float front = S(x, 1215, 1109) * S(y, 141, 428);
        q += V(-.61f, -.13f) * (_wind * front);
        float ponytail = S(x, 1428, 1591) * S(y, 3, 378) * S(y, 856, 552);
        float ripple = _wind + 22 * Sin(2.21f * _time - y * .008f);
        q += V(-ripple * ponytail, -.07f * ripple * ponytail);
        float knot = S(x, 1366, 1448) * S(x, 1586, 1515) * S(y, 631, 814) * S(y, 958, 909);
        q += V(-.76f, -.24f) * (knot * _wind);
        float flowers = S(x + .72f * y, 2068, 2193);
        q = q.Lerp(p + V(-21 - .46f * _wind, 7 * Sin(_time * 1.54f)), flowers);
        // The original branch exits at the right edge. Extend only the out-of-focus
        // flowers, leaving the character at the same scale on wider screens.
        q.X += S(x, 1770, 1920) * Max(67, _width - _offset - 1857);
        q.Y += S(y, 1032, 1080) * 12;
        q.Y = Mathf.Lerp(y - 6, q.Y, S(y, 0, 146));
        return q;
    }

    private Vector2 GripPose(Vector2 p)
    {
        return p.Lerp(_hand * p, S(p.X, 1165, 1048) * S(p.Y, 1104, 1016));
    }

    private Vector2 FlyingHair(Vector2 p)
    {
        float x = p.X, y = p.Y;
        // Both sides of the occlusion slide along the same tangent. This keeps
        // continuous curves even when the hand and the wind move in opposition.
        float slide = (_wind + 25 * Sin(_time * 2.19f + x * .0063f)) * S(x, 1263, 640);
        Vector2 q = p - V(.848f, 1) * slide;
        q = _hand * q;
        q = q.Lerp(ProfilePose(p), S(x, 1042, 1283));
        q.Y = Mathf.Lerp(q.Y, y + 12, S(y, 972, 1080));
        return q;
    }

    private void Windblown(float t)
    {
        var fog = new Color("afa5ba");
        var violet = new Color("4f425e");
        var blue = new Color("251f39");
        // The hair continues behind the hand. Paint the wisps running furthest
        // into the mist first, then the two original segments of each lock.
        for (int i = 0; i < 4; ++i)
        {
            float s = i / 3f;
            float phase = 2 * t - .83f * i;
            var a = ProfilePose(V(1305, 475));
            var d = V(513 - _wind * 2 + 210 * s + 56 * Cos(phase), 1165 + 110 * Sin(phase));
            var b = V(1092, 766 + 72 * s - _wind);
            var c = V(214 + 521 * s - 1.47f * _wind, 767 + 91 * Sin(phase + .47f) - _wind);
            float w = i == 1 ? 28 : 5;
            Stroke(a, b, c, d, 3, w, .5f, new(violet, .79f), new(fog, .39f), 48);
        }
        var red = new Color("b22c53");
        var ribbon = ProfilePose(V(1293, 484));
        var mid = V(899 - .88f * _wind, 527 + 21 * Sin(2.68f * t));
        var tip = V(976 - _wind * 1.7f, 430 + 55 * Sin(2.68f * t - .81f));
        Stroke(ribbon, V(1133, 688 - _wind), V(911 - _wind * 1.16f, 664), mid,
            5, 14, 28, new(red, .43f), new(red, .29f), 28);
        Stroke(mid, mid + (mid - V(911 - _wind * 1.16f, 664)) * .25f, tip + V(-47, 36), tip, 28, 21, 0, new(red, .29f), new(red, 0));
        Stroke(ProfilePose(V(1336, 523)), V(925 - _wind, 929), V(632 - _wind, 848), V(603 - _wind, 1146),
            .4f, 6, 11, new(violet, .53f), new(fog, .6f), 38);
        Stroke(ProfilePose(V(1327, 500)), FlyingHair(V(1145, 767)), FlyingHair(V(958, 903)), V(889 - _wind, 1130),
            5, 29, 4, violet, new(blue, .89f), 34);
        Stroke(FlyingHair(V(1128, 704)), FlyingHair(V(1004, 839)), FlyingHair(V(922, 1009)), V(901 - _wind * .45f, 1138),
            6, 11, 4, violet, blue, 36);
        Stroke(FlyingHair(V(1018, 783)), FlyingHair(V(976, 851)), FlyingHair(V(811, 969)), V(793 - _wind * .9f, 1125),
            14, 43, 32, violet, blue, 44);
        WinterParts.Locks.Draw(this, FlyingHair);
        WinterParts.Ends.Draw(this, FlyingHair);
        Stroke(ProfilePose(V(1345, 536)), FlyingHair(V(1212, 611)), V(1035 - _wind, 893), V(1041 - _wind * .4f, 1120),
            .4f, 5.3f, 11, violet, blue, 37);
        Stroke(ProfilePose(V(1345, 500)), V(1288, 666), V(1060 - _wind, 829), V(1169 - _wind * .66f, 1029),
            1, 5, 3, violet, blue, 39);
    }

    private void Flock(float t)
    {
        float bow = S(Sin(1.02f * t - .059f), .01f, 1);
        float breath = Sin(1.54f * t);
        _gustFront = Exp(-1.15f * t);
        _wind = 24 * Sin(t * 1.81f) + 10 * Sin(t * 3.53f + .46f) + 72 * _gustFront * Sin(t * 3.9f - .72f);
        _snowShift = V(-7 * bow + 6 * Cos(.96f * t), 3.8f * breath + 3 * bow);
        _snowFace = Tilt(V(1376, 512), -.058f * bow + .012f * Cos(.99f * t) + .069f * _gustFront,
            _snowShift + V(-8 * bow, 6 * bow - 4));
        _hand = Tilt(V(1106, 1018), -.041f * bow + .014f * Sin(1.52f * t - .56f) + .12f * _gustFront, _snowShift * .51f);
        Crossing(t);
        float fly = Fraction(t / 8.26f + .165f);
        float route = _width + 1330;
        float x = _width + 642 - fly * 1.79f * route;
        if (x > -550)
        {
            float y = 337 + 372 * Cos(7.2f * fly + .13f);
            float glide = S(Sin(fly * 13.7f), .44f, .99f);
            Bird(V(x - _offset, y), 302 + 139 * fly, .13f + .2f * Sin(fly * 7.2f), .38f * Cos(fly * 5),
                11.6f * t + 2.4f, glide, new(1, 1, 1, .926f));
        }
        DriftingLight(t, 53, new Color(.99f, .996f, 1, .87f), -121, -63, 6, 104);
        Windblown(t);
        var silkTop = ProfilePose(V(1695, 209));
        var silkEnd = ProfilePose(V(1706, 411));
        Stroke(silkTop, silkTop + V(74, 97), silkEnd + V(28 + _wind * .69f, -61), silkEnd,
            15, 8, 5, new("e6a3b1"), new("ac1735"));
        var spray = ProfilePose(V(1874, 385));
        Stroke(spray, spray + V(-81, -33), spray + V(-112, 3 + _wind), spray + V(-129, 34 - _wind * .38f),
            21, 7, .1f, new("d46074"), new(1, .673f, .739f, .16f));
        WinterParts.Profile.Draw(this, ProfilePose);
        WinterParts.Grip.Draw(this, GripPose);
        float blink = Blink(t, 6.16f, .65f, 2.47f) + Blink(t, 6.16f, 4.47f, 1.42f);
        Eye(_snowFace, WinterRight, blink, V(1268, 334), new("aca3ab"), new("ab9da6"), new("110f1d"));
        if (blink > 0)
        {
            var dark = new Color(new Color("181321"), S(blink, .21f, .92f));
            var purple = new Color(new Color("342f44"), dark.A);
            var q = _snowFace * V(1312, 317);
            Space(8);
            Pair(_snowFace * V(1284, 314), _snowFace * V(1309, 313), purple, purple, true);
            Pair(_snowFace * V(1309, 330), q, dark, purple, false);
            Pair(_snowFace * V(1319, 335), _snowFace * V(1317, 326), dark, purple, false);
            Pair(_snowFace * V(1321, 337), _snowFace * V(1321, 337), dark, dark, false);
            Stroke(_snowFace * V(1264, 304), _snowFace * V(1276, 313), _snowFace * V(1282, 319),
                _snowFace * V(1296, 332), 2, 7, 0, purple, dark);
        }
        Snowfall(t);
        DriftingLight(t, 25, new Color(1, 1, 1, .99f), -236, -91, 13, 354);
    }
}
