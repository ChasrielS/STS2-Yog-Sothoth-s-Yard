using Godot;
using static System.MathF;

namespace YogSothothsYard.Scripts;

public partial class LingPainting
{
    private static class PondParts
    {
        public static readonly Cut Tie = new("""
            M 773 1080 Q 793 1029 805 946 Q 802 803 786 699 Q 781 618 783 601
            Q 795 581 849 544 Q 834 544 834 550 L 845 539
            Q 833 516 766 481 Q 622 385 614 331 Q 612 316 620 311
            Q 639 306 673 282 Q 748 235 864 202 Q 901 158 935 145
            Q 839 113 924 63 Q 934 63 944 94 L 963 123 L 973 112 L 987 87
            Q 1008 81 1020 72 L 1010 58 Q 993 72 988 69 L 1008 44 Q 1013 41 1024 51
            L 1057 64 C 1062 44 1109 21 1140 31 Q 1184 39 1182 102
            Q 1174 35 1115 36 Q 1077 40 1076 66 C 1103 55 1138 101 1157 117
            L 1174 145 Q 1195 180 1249 214 Q 1261 225 1253 244 L 1204 365
            Q 1155 492 1124 545 L 1058 609 Q 1047 635 1039 653 L 1018 665
            Q 991 697 1090 817 Q 1113 844 1143 895 Q 1203 939 1191 1080 Z

            M 713 348 Q 802 277 845 264 Q 820 309 800 294 Q 818 307 844 294
            L 856 321 Q 810 379 833 407 Q 821 391 838 360 Q 836 376 846 390
            Q 855 365 865 367 Q 853 383 866 438
            Q 782 416 713 348 Z
            M 844 383 Q 841 369 845 356 L 864 341 Q 857 356 844 383 Z
            M 888 380 Q 890 436 909 443 L 947 478 Q 975 477 969 447
            L 962 432 L 927 433 Q 921 432 910 416 Z
            M 882 401 L 887 429 L 878 421 Z
            M 879 429 L 897 442 L 887 460 Z
            M 908 124 Q 892 95 927 79 Q 940 80 940 101 Q 938 118 959 132
            L 956 138 L 943 139 Z
            M 1081 397 L 1109 384 L 1092 415 L 1054 439 Z
            M 1009 742 Q 1024 768 1027 798 L 1011 787 Z
            """, 24);

        public static readonly Cut FarHair = new("""
            M 1101 565 L 1130 527 Q 1130 565 1130 615 Q 1131 654 1115 768
            Q 1116 828 1138 894 L 1085 818 Q 1079 747 1090 667
            Q 1056 687 1027 647 Q 1056 673 1092 654 Q 1092 615 1101 565 Z
            """);
        public static readonly Cut Fall = new("""
            M 1197 386 L 1206 369 C 1220 432 1243 564 1201 652
            Q 1211 668 1220 694 C 1291 846 1328 1014 1326 1080
            L 1290 1080 Q 1239 1051 1210 911 Q 1148 834 1142 694 C 1141 603 1119 597 1127 532 Q 1161 471 1197 386 Z
            M 1202 418 Q 1193 501 1200 643 C 1231 578 1224 475 1202 418 Z
            M 1236 833 L 1237 938 Q 1265 948 1280 938 Z
            M 1238 941 Q 1248 1005 1287 1046 Q 1296 984 1281 941 Q 1263 949 1238 941 Z
            M 1158 778 Q 1174 863 1203 887 Q 1179 836 1158 778 Z
            """, 21);
        public static readonly Cut TieRibbon = new("""
            M 1208 363 L 1221 320 Q 1245 405 1311 474 C 1365 547 1382 543 1368 632
            L 1364 629 Q 1355 546 1271 441 Q 1232 402 1208 363 Z
            """, 14);
    }

    private Transform2D _pondHead, _tieRibbon;
    private Vector2 _pondShift, _leftElbow, _rightElbow, _pull, _hairRoot;
    private float _breeze, _gust;
    private Vector2 TiePose(Vector2 p)
    {
        float x = p.X, y = p.Y;
        float head = S(y, 508, 400);
        Vector2 q = (p + _pondShift * S(y, 1032, 521)).Lerp(_pondHead * p, head);
        // The hands meet the tie; the elbows travel on opposite sides of it.
        float far = S(x, 858, 714) * S(y, 119, 198);
        float near = S(x, 1094, 1222) * S(y, 106, 200);
        q += _leftElbow * far + _rightElbow * near;
        q += _pull * (S(x, 948, 1023) * S(y, 173, 82)) * S(x, 1174, 1100);
        q.X -= _breeze * S(x, 897, 832) * S(x, 776, 845) * S(y, 298, 387) * S(y, 479, 423) * .22f;
        q.Y += _breeze * S(x, 986, 915) * S(y, 158, 91) * .18f;
        return q;
    }

    private Vector2 LongHair(Vector2 p)
    {
        float y = p.Y, phase = (y - 377) * .0023f;
        float wave = 47 * Sin(_time * 2.2f - phase) + 22 * Sin(_time * 3.24f - phase * 2.65f)
            + 101 * _gust * Sin(_time * 2.2f - phase + 1.39f);
        float shift = wave * S(y, 380, 1050);
        return p + _hairRoot * S(y, 948, 425) + V(shift, -Abs(shift) * .25f * S(y, 1060, 866) + 7 * S(y, 958, 1080));
    }

    private Vector2 BackLock(Vector2 p)
    {
        float sway = S(p.X, 1046, 1134) * S(p.Y, 524, 689) * S(p.Y, 811, 703) * .28f;
        float curl = S(p.X, 1090, 1040) * S(p.Y, 598, 649);
        var tied = p + _hairRoot * S(p.Y, 755, 519) + V(sway * (_breeze + 33 * _gust) - 7 * S(p.Y, 759, 811), 2 * sway);
        return tied.Lerp(TiePose(p) + V(-4, -1), curl);
    }

    private Vector2 Ribbon(Vector2 p)
    {
        float u = S(p.Y, 368, 636);
        float curve = 44 * Sin(_time * 3.02f - 3.2f * u) + _breeze;
        p += V(curve * u, -.38f * curve * u);
        return _tieRibbon * p;
    }

    private void Pond(float t)
    {
        float lift = Exp(-1.97f * t) * Cos(t * 4.06f);
        float gather = S(Cos(1.19f * t + .51f), .19f, 1);
        float breath = Sin(1.65f * t + .17f);
        _gust = Exp(-1.01f * t);
        _breeze = 21 * Sin(2.06f * t) + 17 * Sin(1.53f * t - .63f) + 57 * _gust * Cos(t * 3.48f - .57f);
        _pondShift = V(6 * Sin(t * 1.19f) - gather * 6 + 9 * lift, -5 * breath + 5 * lift);
        _pondHead = Tilt(V(971, 439), -.104f * lift - .024f * breath + .047f * gather,
            _pondShift + V(3 * Sin(t * .93f), 9 * lift - 5 * gather));
        _leftElbow = V(-23 * gather + 8 * breath - 9 * lift, 39 * lift + 13 * breath - 22 * gather);
        _rightElbow = V(16 * gather + 10 * lift, -34 * lift + 22 * gather - 9 * breath);
        _pull = V(16 * gather - 26 * lift, -12 * gather + 33 * lift);
        _hairRoot = TiePose(V(1199, 379)) - V(1199, 379);
        _tieRibbon = Tilt(V(1214, 347), -.38f - .29f * Sin(2.4f * t - .4f) - .44f * _gust, TiePose(V(1214, 347)) - V(1214, 347));

        Petals(t, false);
        DriftingLight(t, 49, new Color(1, .985f, .842f, .92f), 42, 27, 3.8f, 178);
        PondParts.FarHair.Draw(this, BackLock);
        PondParts.Fall.Draw(this, LongHair);
        PondParts.TieRibbon.Draw(this, Ribbon);
        var knot = TiePose(V(1151, 118));
        var red = new Color("922826");
        Stroke(knot, knot + V(63, -4 + _breeze * .24f), knot + V(124, -4 - _breeze), knot + V(91, 84 - _breeze),
            11, 4, .1f, red, new(red, .94f));
        Stroke(knot, knot + V(26, 0), knot + V(42, -1), knot + V(68, 13 - _breeze * .45f),
            3, 4, 0, new("ffc2a0"), new("ef5846"));

        PondParts.Tie.Draw(this, TiePose);
        float blink = S(t, .46f, .11f) + Blink(t, 4.78f, 3.31f, 1.22f) + Blink(t, 9.56f, 7.55f);
        Eye(_pondHead, PondLeft, blink, V(910, 320), new("dac1b4"), new("d7b8af"), new("251510"));
        Eye(_pondHead, PondRight, blink, V(999, 342), new("ead2c0"), new("dfbcae"), new("231014"));
        Tassel(t);
        Petals(t, true);
        Butterflies(t);
        DriftingLight(t, 21, new Color(1, .983f, .811f, .98f), 85, 59, 7.4f, 386);
    }
}
