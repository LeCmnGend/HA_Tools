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
(defun c:ha_stk1 () (command "STK1") (princ))
(defun c:import_stk1 () (command "Import_STK1") (princ))
(defun c:import_stk_v21 () (command "Import_STK_v21") (princ))
(defun c:hieuchinhstk1 () (command "hieuchinhstk1") (princ))
(defun c:chenthongkestk1 () (command "chenthongkestk1") (princ))
(defun c:tonghopthepstk1 () (command "TongHopThepstk1") (princ))
(defun c:tonghopthepstk2old1 () (command "TongHopThepstk2old1") (princ))
(defun c:tonghopthepstk21 () (command "TongHopThepstk21") (princ))

(c:HA_STK_LOAD)
(princ)
