;; HA_CONFIG CUIX startup loader for HA_CTK managed commands.
;; AutoCAD 2024 uses the net48 build. AutoCAD 2025-2027 use the net10 build.
(defun HA_CTK_NETLOAD (/ ver dll)
  (setq ver (getvar "ACADVER"))
  (cond
    ((wcmatch ver "24*") (setq dll "C:/HA_TOOL/HA_CTK_lisp/HA_CTK.dll"))
    ((wcmatch ver "25*,26*") (setq dll "C:/HA_TOOL/HA_CTK_lisp/HA_CTK_net10.dll"))
    (T (setq dll nil))
  )
  (cond
    ((null dll)
      (prompt (strcat "\nHA_CTK: AutoCAD version " ver " has no matching DLL.")))
    ((not (findfile dll))
      (prompt (strcat "\nHA_CTK: DLL not found: " dll)))
    (T
      (command-s "_.NETLOAD" dll)
      (prompt (strcat "\nHA_CTK loaded for AutoCAD " ver ".")))
  )
  (princ)
)

;; CTK aliases are defined here as well as in HA_CTK.lsp; neither loader requires the other.
(defun c:itk1 () (command-s "HA_CTK_IMPORT") (princ))
(defun c:ctkk1 () (command-s "HA_CTK_MAIN") (princ))
(defun c:thtt1 () (command-s "HA_CTK_TONGHOPTHEP") (princ))
(defun c:tht221 () (command-s "HA_CTK_TONGHOPTHEP2") (princ))
(defun c:tht331 () (command-s "HA_CTK_TONGHOPTHEP3") (princ))
(defun c:thdd1 () (command-s "HA_CTK_TONGHOPCOTDAI") (princ))
(defun c:thll1 () (command-s "HA_CTK_TONGHOPLAI") (princ))
(defun c:ctii1 () (command-s "HA_CTK_CHENTHONGKE") (princ))
(defun c:ctmm1 () (command-s "HA_CTK_HIEUCHINHTHONGKE2") (princ))
(defun c:cte1 () (command-s "HA_CTK_XUATEXCEL") (princ))
(defun c:ctc1 () (command-s "HA_CTK_LAYDULIEUTK") (princ))
(defun c:hccdd1 () (command-s "HA_CTK_HIEUCHINHCHIEUDAINOITHEP") (princ))
(defun c:tht21 () (command-s "HA_CTK_TONGHOPTHEP2") (princ))
(defun c:tht31 () (command-s "HA_CTK_TONGHOPTHEP3") (princ))
(defun c:thl1 () (command-s "HA_CTK_TONGHOPLAI") (princ))

;; STK loads independently from its standalone loader.
(defun HA_STK_NETLOAD (/ ver dll)
  (setq ver (getvar "ACADVER"))
  (cond
    ((wcmatch ver "24*") (setq dll "C:/HA_TOOL/HA_STK_LISP/HA_STK.dll"))
    ((wcmatch ver "25*,26*") (setq dll "C:/HA_TOOL/HA_STK_LISP/HA_STK_net10.dll"))
    (T (setq dll nil)))
  (cond
    ((null dll) (prompt (strcat "\nHA_STK: AutoCAD version " ver " has no matching DLL.")))
    ((not (findfile dll)) (prompt (strcat "\nHA_STK: DLL not found: " dll)))
    (T (command-s "_.NETLOAD" dll)))
  (princ))
(defun c:ha_stk1 () (command-s "STK1") (princ))

;; LAT is centralized here so the CUIX does not depend on HA_LAT.lsp.
(defun HA_LAT_NETLOAD (/ ver dll)
  (setq ver (getvar "ACADVER"))
  (cond
    ((wcmatch ver "24*") (setq dll "C:/HA_TOOL/HA_LAT_lisp/HA_LAT.dll"))
    ((wcmatch ver "25*,26*") (setq dll "C:/HA_TOOL/HA_LAT_lisp/HA_LAT_net10.dll"))
    (T (setq dll nil)))
  (cond
    ((null dll) (prompt (strcat "\nHA_LAT: AutoCAD version " ver " has no matching DLL.")))
    ((not (findfile dll)) (prompt (strcat "\nHA_LAT: DLL not found: " dll)))
    ((and (boundp 'ha-lat-loaded) ha-lat-loaded) nil)
    (T (command-s "_.NETLOAD" dll) (setq ha-lat-loaded T)))
  (princ))
;; LAT comparison aliases: every public alias carries the version suffix 1.
;; Keep the historical short names for existing CUIX/macros.
(defun c:latat1 () (command-s "HA_LAT_AT1") (princ))
(defun c:latatk1 () (command-s "HA_LAT_ATK1") (princ))
(defun c:latdraw1 () (command-s "HA_LAT_DRAW1") (princ))
(defun c:at1 () (c:latat1) (princ))
(defun c:atk1 () (c:latatk1) (princ))

;; RCC aliases load the managed assembly directly, independently of HA_RCC_LISP.lsp.
(defun HA_RCC_NETLOAD (/ ver dll result)
  (setq ver (getvar "ACADVER"))
  (cond
    ((wcmatch ver "24*") (setq dll "C:/HA_TOOL/HA_RCC lisp/HA_RCC_LISP.dll"))
    ((wcmatch ver "25*,26*") (setq dll "C:/HA_TOOL/HA_RCC lisp/HA_RCC_LISP_net10.dll"))
    (T (setq dll nil)))
  (cond
    ((null dll) (prompt (strcat "\nHA_RCC: AutoCAD version " ver " has no matching DLL.")) nil)
    ((not (findfile dll)) (prompt (strcat "\nHA_RCC: DLL not found: " dll)) nil)
    ((and (boundp 'ha-rcc-central-loaded) ha-rcc-central-loaded) T)
    (T
      (setq result (vl-catch-all-apply 'command-s (list "_.NETLOAD" dll)))
      (if (vl-catch-all-error-p result)
        (progn (prompt (strcat "\nHA_RCC: NETLOAD failed: " (vl-catch-all-error-message result))) nil)
        (progn (setq ha-rcc-central-loaded T) T)))))
(defun c:rcc1 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_DRAW")) (princ))
(defun c:rccdraw_quick1 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_DRAW_QUICK")) (princ))
(defun c:rca1 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_ANCHOR")) (princ))
(defun c:rcg1 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_GET_STORY")) (princ))
(defun c:rc11 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_WALL_STEEL_1")) (princ))
(defun c:rc21 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_WALL_STEEL_2")) (princ))
(defun c:rc31 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_WALL_STEEL_3")) (princ))
(defun c:rc41 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_WALL_STIRRUP_1")) (princ))
(defun c:rc51 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_WALL_STIRRUP_2")) (princ))
(defun c:rcf1 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_SET_FI")) (princ))
(defun c:rss1 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_SET_SYMBOL")) (princ))
(defun c:rss21 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_SET_SYMBOL_2")) (princ))
(defun c:rn11 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_NOTES_1")) (princ))
(defun c:rn21 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_NOTES_2")) (princ))
(defun c:rn31 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_NOTES_3")) (princ))
(defun c:rtk1 () (if (HA_RCC_NETLOAD) (command-s "HA_RCC_TK_1")) (princ))

(HA_CTK_NETLOAD)
(HA_STK_NETLOAD)
(HA_LAT_NETLOAD)
(princ)
