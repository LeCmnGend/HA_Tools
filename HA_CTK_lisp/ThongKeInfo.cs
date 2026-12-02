using Microsoft.VisualBasic.CompilerServices;

namespace HA_CTK
{
    // Field names follow the CTK data structure in the DSG, RCB and RCCd sources.
    public struct ThongKeInfo
    {
        public int A_Symbol;
        public string B_Name;
        public int C_Type;
        public int D_Fi;
        public int E_SL;
        public int F_L1;
        public int G_L2;
        public int H_L3;
        public int I_L4;
        public int J_L5;
        public int K_L6;
        public int L_L7;
        public int M_M;
        public int N_R;
        public int P_D;
        public int Q_H;
        public string xData;

        // Original kcs_common.clsCTK.Get_SicmaL has no C_Type=66 case;
        // the switch falls through to zero for 66. C_Type 67 uses
        // F_L1+G_L2+H_L3+I_L4+M_M (then its dedicated drawing path).
        // The geometric mesh length is a separate Add_TK_Type67_Ex drawing path.
        public bool TryGetSicmaL(out int length)
        {
            checked
            {
                switch (C_Type)
                {
                    case -1: case 0: case 1: length = G_L2; return true;
                    case 2: case 3: case 4: length = G_L2 + 2 * M_M; return true;
                    case 5: length = F_L1 + G_L2; return true;
                    case 6: length = F_L1 + G_L2 + M_M; return true;
                    case 7: length = F_L1 + G_L2 + 2 * M_M; return true;
                    case 8: case 9: length = F_L1 + G_L2 + H_L3; return true;
                    case 10: length = F_L1 + G_L2 + H_L3 + M_M; return true;
                    case 11: length = F_L1 + G_L2 + H_L3 + 2 * M_M; return true;
                    case 12: length = F_L1 + 2 * G_L2 + 2 * M_M; return true;
                    case 13: length = 2 * F_L1 + 2 * G_L2 + 2 * M_M; return true;
                    case 14: length = 2 * F_L1 + 2 * G_L2 + H_L3; return true;
                    case 15: length = System.Convert.ToInt32(new decimal(System.Math.PI * P_D + 2 * M_M)); return true;
                    case 16: case 20: case 38: case 39: case 46: case 47: case 52: case 54: case 61: case 62: case 63:
                        length = F_L1 + G_L2 + H_L3; return true;
                    case 17: case 58: case 59: case 60: length = F_L1 + G_L2; return true;
                    case 18: length = F_L1 + G_L2 + M_M; return true;
                    case 19: length = F_L1 + G_L2 + 2 * M_M; return true;
                    case 21: length = F_L1 + G_L2 + 2 * H_L3 + I_L4 + J_L5; return true;
                    case 22: case 26: case 30: case 35: case 57: length = F_L1 + G_L2 + H_L3 + 2 * M_M; return true;
                    case 23: case 24: case 36: case 49: case 64: length = F_L1 + G_L2 + H_L3 + I_L4; return true;
                    case 25: case 31: case 51: length = F_L1 + G_L2 + H_L3 + I_L4 + 2 * M_M; return true;
                    case 27: case 37: case 42: length = 2 * F_L1 + 2 * G_L2 + H_L3; return true;
                    case 28: length = 2 * F_L1 + 2 * M_M; return true;
                    case 29: length = 4 * F_L1 + 2 * M_M; return true;
                    case 32: length = 2 * F_L1 + 2 * G_L2 + 2 * M_M + N_R; return true;
                    case 33: length = 2 * F_L1 + 2 * G_L2 + 2 * H_L3 + I_L4; return true;
                    case 34: length = 2 * F_L1 + 2 * G_L2 + H_L3 + 2 * M_M; return true;
                    case 40: length = System.Convert.ToInt32(new decimal((double)(2 * F_L1 + 2 * G_L2) + System.Math.PI * N_R)); return true;
                    case 41: length = 2 * F_L1 + G_L2; return true;
                    case 43: case 50: case 65: length = F_L1 + G_L2 + H_L3 + I_L4 + M_M; return true;
                    case 44: length = F_L1 + G_L2 + 2 * H_L3 + 2 * I_L4 + J_L5 + K_L6; return true;
                    case 45: length = F_L1 + G_L2 + H_L3 + 2 * I_L4 + 2 * J_L5 + K_L6 + L_L7; return true;
                    case 48: case 53: case 55: case 56: length = F_L1 + G_L2 + H_L3 + M_M; return true;
                    case 67: length = F_L1 + G_L2 + H_L3 + I_L4 + M_M; return true;
                    default: length = 0; return false;
                }
            }
        }

        // Drawing callers differ from Get_SicmaL for these shapes.
        public bool TryGetDrawingLength(out int length)
        {
            checked
            {
                switch (C_Type)
                {
                    case 15: length = Conversions.ToInteger(3.14 * P_D + 2 * M_M); return true;
                    case 32: length = Conversions.ToInteger(3.14 * N_R + 2 * F_L1 + 2 * G_L2 + 2 * M_M); return true;
                    case 35: length = F_L1 + 2 * G_L2 + 2 * M_M; return true;
                    case 40: length = Conversions.ToInteger(3.14 * N_R + 2 * F_L1 + 2 * G_L2); return true;
                    // Type 66 has no block writer in Draw_TK_Unit and no
                    // Get_SicmaL case in the reference switch.
                    case 67: length = Conversions.ToInteger(System.Math.Pow(System.Math.Pow(P_D * System.Math.PI, 2) + System.Math.Pow(F_L1, 2), 0.5) * E_SL); return true;
                    default: return TryGetSicmaL(out length);
                }
            }
        }

        // shortcut: format follows the CTK app; verify equivalence against a real DSG .tk6 file.
        public string Get_to_String()
        {
            return "A_Symbol:" + Conversions.ToString(A_Symbol)
                + "$B_Name:" + B_Name + "$C_Type:" + Conversions.ToString(C_Type)
                + "$D_Fi:" + Conversions.ToString(D_Fi) + "$E_SL:" + Conversions.ToString(E_SL)
                + "$F_L1:" + Conversions.ToString(F_L1) + "$G_L2:" + Conversions.ToString(G_L2)
                + "$H_L3:" + Conversions.ToString(H_L3) + "$I_L4:" + Conversions.ToString(I_L4)
                + "$J_L5:" + Conversions.ToString(J_L5) + "$K_L6:" + Conversions.ToString(K_L6)
                + "$L_L7:" + Conversions.ToString(L_L7) + "$M_M:" + Conversions.ToString(M_M)
                + "$N_R:" + Conversions.ToString(N_R) + "$P_D:" + Conversions.ToString(P_D)
                + "$Q_H:" + Conversions.ToString(Q_H) + "$xData:" + xData;
        }

        // shortcut: record layout follows the CTK app; verify against files produced by DSG.
        public void Set_from_String(string record)
        {
            try
            {
                foreach (string field in record.Split('$'))
                {
                    int separator = field.IndexOf(':');
                    if (separator < 0) continue;
                    string value = field.Substring(separator + 1);
                    switch (field.Substring(0, separator))
                    {
                        case "A_Symbol": A_Symbol = Conversions.ToInteger(value); break;
                        case "B_Name": B_Name = value; break;
                        case "C_Type": C_Type = Conversions.ToInteger(value); break;
                        case "D_Fi": D_Fi = Conversions.ToInteger(value); break;
                        case "E_SL": E_SL = Conversions.ToInteger(value); break;
                        case "F_L1": F_L1 = Conversions.ToInteger(value); break;
                        case "G_L2": G_L2 = Conversions.ToInteger(value); break;
                        case "H_L3": H_L3 = Conversions.ToInteger(value); break;
                        case "I_L4": I_L4 = Conversions.ToInteger(value); break;
                        case "J_L5": J_L5 = Conversions.ToInteger(value); break;
                        case "K_L6": K_L6 = Conversions.ToInteger(value); break;
                        case "L_L7": L_L7 = Conversions.ToInteger(value); break;
                        case "M_M": M_M = Conversions.ToInteger(value); break;
                        case "N_R": N_R = Conversions.ToInteger(value); break;
                        case "P_D": P_D = Conversions.ToInteger(value); break;
                        case "Q_H": Q_H = Conversions.ToInteger(value); break;
                        case "xData": xData = value; break;
                    }
                }
            }
            catch
            {
                // Match clsCTK.Set_from_String: preserve fields parsed before
                // the malformed value and suppress the conversion exception.
            }
        }

        // shortcut: field mappings and conversion follow 0x06002AFF; verify write order on conversion failure.
        public void Set_from_Value(object Type_ID, object Fi, object SL,
            object tL1, object tL2, object tL3, object tL4, object tL5, object tL6, object tL7,
            object tM, object tD, object tR, object tH)
        {
            C_Type = Conversions.ToInteger(Type_ID);
            D_Fi = Conversions.ToInteger(Fi);
            E_SL = Conversions.ToInteger(SL);
            F_L1 = Conversions.ToInteger(tL1);
            G_L2 = Conversions.ToInteger(tL2);
            H_L3 = Conversions.ToInteger(tL3);
            I_L4 = Conversions.ToInteger(tL4);
            J_L5 = Conversions.ToInteger(tL5);
            K_L6 = Conversions.ToInteger(tL6);
            L_L7 = Conversions.ToInteger(tL7);
            M_M = Conversions.ToInteger(tM);
            N_R = Conversions.ToInteger(tR);
            P_D = Conversions.ToInteger(tD);
            Q_H = Conversions.ToInteger(tH);
        }

        // DSG Get_M (0x06002AFC) uses mul.ovf at IL_0092; the caller supplies the configured factor.
        public int GetM(int stirrupHookFactor)
        {
            return checked(D_Fi * stirrupHookFactor);
        }
    }
}
