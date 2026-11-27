(setq ha-stk-lsp-name "@HA_STK_LSP_NAME@")
(setq ha-stk-build-dir "@HA_STK_BUILD_DIR@")
(setq ha-stk-publish-dir "C:/HA_TOOL/HA_STK_LISP")

(defun c:HA_STK_LOAD (/ ver dll-path)
  (setq ver (getvar "ACADVER"))
  (cond
    ((wcmatch ver "24*") (setq dll-path (strcat ha-stk-publish-dir "/HA_STK.dll")))
    ((wcmatch ver "25*,26*") (setq dll-path (strcat ha-stk-publish-dir "/HA_STK_net10.dll")))
    (T (setq dll-path nil)))
  (cond
    ((null dll-path) (prompt (strcat "\nHA_STK: AutoCAD version " ver " has no matching DLL.")))
    ((not (findfile dll-path)) (prompt (strcat "\nHA_STK: DLL not found: " dll-path)))
    (T (command "_.NETLOAD" dll-path)))
  (princ))

(defun c:ha_stk1 () (command "STK1") (princ))

(c:HA_STK_LOAD)
(princ)
