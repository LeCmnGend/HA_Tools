using System;

namespace HA_CTK
{
    public static class CtkStatistics
    {
        public static int TK_Num;
        public static int StirrupHookFactor = 10;
        public static ThongKeInfo[] TK_List = new ThongKeInfo[1001];

        // CTK_Start_New (original kcs_common.clsCTK, 06000C8A): reset the
        // one-based table and keep slot zero as the required sentinel.
        public static void CTK_Start_New()
        {
            TK_Num = 0;
            TK_List = new ThongKeInfo[1];
        }

        // CTK molThongKe.Get_M (06000CB7) multiplies the diameter by the configured factor.
        internal static int GetMainFormM(int diameter, HaCtkSettings settings) => checked(diameter * settings.StirrupHookFactor);

        // shortcut: field assignments follow recovered IL; call-time module state remains unverified.
        public static void Add_TK_Rebar_L1_L2_R(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal R)
        {
            Add_TK_Rebar_L1_L2(Type_ID, SH, Fi, SL, L1, L2);
            if (SL != 0) TK_List[TK_Num].N_R = Convert.ToInt32(R);
        }

        // shortcut: field assignments follow recovered IL; call-time module state remains unverified.
        public static void Add_TK_Rebar_L1_L2_L3(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, string xData = "")
        {
            Add_TK_Rebar_L1_L2(Type_ID, SH, Fi, SL, L1, L2, xData);
            if (SL != 0) TK_List[TK_Num].H_L3 = Convert.ToInt32(L3);
        }

        // shortcut: follows the saved DSG module-state snapshot; validate call-time state and proxy bindings.
        public static void Add_TK_Rebar_L1(int Type_ID, string SH, int Fi, int SL, decimal L1, string xData = "")
        {
            if (SL == 0)
                return;

            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;

            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
            TK_List[TK_Num].xData = xData;
        }

        // shortcut: follows the saved DSG module-state snapshot; validate call-time state and proxy bindings.
        public static void Add_TK_Rebar_L1_L2(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, string xData = "")
        {
            if (SL == 0)
                return;

            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;

            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].xData = xData;
        }

        // shortcut: follows the saved DSG module-state snapshot; validate call-time state and proxy bindings.
        public static void Add_TK_Rebar_L2(int Type_ID, string SH, int Fi, int SL, decimal L2, string xData = "")
        {
            if (SL == 0)
                return;

            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;

            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].xData = xData;
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_CK(string Label, int Quantity)
        {
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].B_Name = Label;
            TK_List[TK_Num].A_Symbol = 1;
            TK_List[TK_Num].E_SL = Quantity;
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Rebar_L1_L2_L3_L4(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].I_L4 = Convert.ToInt32(L4);
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].H_L3 = Convert.ToInt32(L3);
            TK_List[TK_Num].E_SL = SL;
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Rebar_L1_L2_L3_L4_L5(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4, decimal L5, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].H_L3 = Convert.ToInt32(L3);
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
            TK_List[TK_Num].I_L4 = Convert.ToInt32(L4);
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].J_L5 = Convert.ToInt32(L5);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Rebar_L1_L2_L3_L4_L5_L6(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4, decimal L5, decimal L6, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].J_L5 = Convert.ToInt32(L5);
            TK_List[TK_Num].K_L6 = Convert.ToInt32(L6);
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].I_L4 = Convert.ToInt32(L4);
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].H_L3 = Convert.ToInt32(L3);
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Rebar_L1_L2_L3_L4_L5_L6_L7(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4, decimal L5, decimal L6, decimal L7, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].L_L7 = Convert.ToInt32(L7);
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].K_L6 = Convert.ToInt32(L6);
            TK_List[TK_Num].I_L4 = Convert.ToInt32(L4);
            TK_List[TK_Num].H_L3 = Convert.ToInt32(L3);
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].J_L5 = Convert.ToInt32(L5);
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].xData = xData;
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Rebar_L1_L2_L3_M(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal M, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].M_M = Convert.ToInt32(M);
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].H_L3 = Convert.ToInt32(L3);
            TK_List[TK_Num].D_Fi = Fi;
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Rebar_L1_L2_L3_L4_M(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal L3, decimal L4, decimal M, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].I_L4 = Convert.ToInt32(L4);
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].M_M = Convert.ToInt32(M);
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].H_L3 = Convert.ToInt32(L3);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L1_L2(int Type_ID, string SH, int Fi, int SL, int L1, int L2, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].F_L1 = L1;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].G_L2 = L2;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].M_M = TK_List[TK_Num].GetM(StirrupHookFactor);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L2(int Type_ID, string SH, int Fi, int SL, int L2, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].G_L2 = L2;
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].M_M = TK_List[TK_Num].GetM(StirrupHookFactor);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_D(int Type_ID, string SH, int Fi, int SL, int D, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].P_D = D;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].M_M = TK_List[TK_Num].GetM(StirrupHookFactor);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L1_L2(int Type_ID, string SH, int Fi, int SL, int L1, int L2)
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].G_L2 = L2;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].F_L1 = L1;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].M_M = TK_List[TK_Num].GetM(StirrupHookFactor);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L1_L2_L3(int Type_ID, string SH, int Fi, int SL, int L1, int L2, int L3)
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].G_L2 = L2;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].H_L3 = L3;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].F_L1 = L1;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].M_M = TK_List[TK_Num].GetM(StirrupHookFactor);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L1_L2_M(int Type_ID, string SH, int Fi, int SL, int L1, int L2, int M)
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].M_M = M;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].F_L1 = L1;
            TK_List[TK_Num].G_L2 = L2;
            TK_List[TK_Num].C_Type = Type_ID;
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L2_M(int Type_ID, string SH, int Fi, int SL, int L2, int M)
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].M_M = M;
            TK_List[TK_Num].G_L2 = L2;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].B_Name = SH;
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L1_L2_M_R(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal M, decimal R, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].M_M = Convert.ToInt32(M);
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].N_R = Convert.ToInt32(R);
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].A_Symbol = 2;
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L1_L2_M_H(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal L2, decimal M, decimal H, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].M_M = Convert.ToInt32(M);
            TK_List[TK_Num].Q_H = Convert.ToInt32(H);
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].G_L2 = Convert.ToInt32(L2);
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L1_M(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal M, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].M_M = Convert.ToInt32(M);
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L1_M_H(int Type_ID, string SH, int Fi, int SL, decimal L1, decimal M, decimal H, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].F_L1 = Convert.ToInt32(L1);
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].B_Name = SH;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].Q_H = Convert.ToInt32(H);
            TK_List[TK_Num].M_M = Convert.ToInt32(M);
        }

        // shortcut: assignments follow recovered IL; verify control flow and proxy bindings at runtime.
        public static void Add_TK_Stirrup_L1_L2_R(int Type_ID, string SH, int Fi, int SL, int L1, int L2, int R, string xData = "")
        {
            if (SL == 0) return;
            TK_Num = checked(TK_Num + 1);
            var resized = new ThongKeInfo[checked(TK_Num + 1)];
            Array.Copy(TK_List, resized, Math.Min(TK_List.Length, resized.Length));
            TK_List = resized;
            TK_List[TK_Num].F_L1 = L1;
            TK_List[TK_Num].G_L2 = L2;
            TK_List[TK_Num].N_R = R;
            TK_List[TK_Num].C_Type = Type_ID;
            TK_List[TK_Num].A_Symbol = 2;
            TK_List[TK_Num].E_SL = SL;
            TK_List[TK_Num].xData = xData;
            TK_List[TK_Num].D_Fi = Fi;
            TK_List[TK_Num].B_Name = SH;
        }
    }
}
