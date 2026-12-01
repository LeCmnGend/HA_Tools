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
      (command "_.NETLOAD" dll)
      (prompt (strcat "\nHA_CTK loaded for AutoCAD " ver ".")))
  )
  (princ)
)

;; CTK aliases are defined here as well as in HA_CTK.lsp; neither loader requires the other.
(defun c:itk1 () (command "HA_CTK_IMPORT") (princ))
(defun c:ctkk1 () (command "HA_CTK_MAIN") (princ))
(defun c:thtt1 () (command "HA_CTK_TONGHOPTHEP") (princ))
(defun c:tht221 () (command "HA_CTK_TONGHOPTHEP2") (princ))
(defun c:tht331 () (command "HA_CTK_TONGHOPTHEP3") (princ))
(defun c:thdd1 () (command "HA_CTK_TONGHOPCOTDAI") (princ))
(defun c:thll1 () (command "HA_CTK_TONGHOPLAI") (princ))
(defun c:ctii1 () (command "HA_CTK_CHENTHONGKE") (princ))
(defun c:ctmm1 () (command "HA_CTK_HIEUCHINHTHONGKE2") (princ))
(defun c:cte1 () (command "HA_CTK_XUATEXCEL") (princ))
(defun c:ctc1 () (command "HA_CTK_LAYDULIEUTK") (princ))
(defun c:hccdd1 () (command "HA_CTK_HIEUCHINHCHIEUDAINOITHEP") (princ))
(defun c:tht21 () (command "HA_CTK_TONGHOPTHEP2") (princ))
(defun c:tht31 () (command "HA_CTK_TONGHOPTHEP3") (princ))
(defun c:thl1 () (command "HA_CTK_TONGHOPLAI") (princ))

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
    (T (command "_.NETLOAD" dll)))
  (princ))
(defun c:ha_stk1 () (command "STK1") (princ))

(HA_CTK_NETLOAD)
(HA_STK_NETLOAD)
(princ)
