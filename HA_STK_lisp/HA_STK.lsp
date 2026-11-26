(setq ha-stk-lsp-name "@HA_STK_LSP_NAME@")
(setq ha-stk-build-dir "@HA_STK_BUILD_DIR@")
(setq ha-stk-publish-dir "C:/HA_TOOL/HA_STK_LISP")

(defun c:HA_STK_LOAD (/ lsp-path dll-path)
  (setq lsp-path (findfile ha-stk-lsp-name))
  (if (not lsp-path) (setq lsp-path (findfile (strcat ha-stk-build-dir "/" ha-stk-lsp-name))))
  (if (not lsp-path) (setq lsp-path (findfile (strcat ha-stk-publish-dir "/" ha-stk-lsp-name))))
  (if lsp-path
    (progn
      (setq dll-path (strcat (vl-filename-directory lsp-path) "/" (vl-filename-base lsp-path) ".dll"))
      (if (findfile dll-path)
        (command "_.NETLOAD" dll-path)
        (prompt (strcat "\nHA_STK: matching DLL not found: " dll-path))))
    (prompt "\nHA_STK: cannot locate the LSP or its published folder."))
  (princ))

(defun c:stk1 () (command "STK1") (princ))
(defun c:ha_stk () (command "STK1") (princ))
(defun c:import_stk () (command "Import_STK") (princ))
(defun c:import_stk_v2 () (command "Import_STK_v2") (princ))
(defun c:hieuchinhstk () (command "hieuchinhstk") (princ))
(defun c:chenthongkestk () (command "chenthongkestk") (princ))
(defun c:tonghopthepstk () (command "TongHopThepstk") (princ))
(defun c:tonghopthepstk2old () (command "TongHopThepstk2old") (princ))
(defun c:tonghopthepstk2 () (command "TongHopThepstk2") (princ))

(c:HA_STK_LOAD)
(princ)
