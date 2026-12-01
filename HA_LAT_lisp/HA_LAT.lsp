;; HA_LAT placeholder for AutoCAD 2024 (.NET Framework 4.8).
(vl-load-com)
(defun c:HA_LAT_LOAD (/ source dll)
  (setq source (findfile "HA_LAT.lsp"))
  (setq dll (if source (findfile (strcat (vl-filename-directory source) "/HA_LAT.dll"))))
  (if (not dll) (setq dll (findfile "C:/HA_TOOL/HA_LAT_lisp/HA_LAT.dll")))
  (if (not dll) (setq dll (findfile "HA_LAT.dll")))
  (if dll
    (if (not (and (boundp 'ha-lat-loaded) ha-lat-loaded))
      (progn
        (command "_.NETLOAD" dll)
        (setq ha-lat-loaded T)))
    (prompt "\nHA_LAT: khong tim thay HA_LAT.dll."))
  (princ))
(defun c:at1 () (command "HA_LAT_AT1") (princ))
(defun c:atk1 () (command "HA_LAT_ATK1") (princ))
(c:HA_LAT_LOAD)
(princ)
