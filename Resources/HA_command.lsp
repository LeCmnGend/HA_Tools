;; HA_CONFIG CUIX startup loader for HA_CTK managed commands.
;; AutoCAD 2024 uses the net48 build. AutoCAD 2025-2027 use the net10 build.
(defun HA_CTK_NETLOAD (/ ver dll)
  (setq ver (getvar "ACADVER"))
  (cond
    ((wcmatch ver "24*") (setq dll "C:/HA_TOOL/HA_CTK/HA_CTK.dll"))
    ((wcmatch ver "25*,26*") (setq dll "C:/HA_TOOL/HA_CTK/HA_CTK_net10.dll"))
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
(HA_CTK_NETLOAD)
(princ)
