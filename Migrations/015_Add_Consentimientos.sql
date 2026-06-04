-- Migración 015: Consentimientos Informados Digitales
-- Fecha: 2026-06-04
-- Tablas: consentimiento_tipo, consentimiento

BEGIN TRANSACTION;

CREATE TABLE consentimiento_tipo (
    id          INT IDENTITY(1,1) PRIMARY KEY,
    nombre      NVARCHAR(200)  NOT NULL,
    texto_legal NVARCHAR(MAX)  NOT NULL,
    activo      BIT            NOT NULL DEFAULT 1
);

INSERT INTO consentimiento_tipo (nombre, texto_legal) VALUES
('Extracción Dental Simple',
 N'Yo, el paciente abajo firmante, declaro haber sido informado/a de manera clara y comprensible sobre el procedimiento de EXTRACCIÓN DENTAL SIMPLE que se me realizará en Clínicas Alegría.

He sido informado/a de:
• La naturaleza del procedimiento: extracción del diente o raíces indicadas bajo anestesia local.
• Los riesgos y complicaciones posibles: dolor postoperatorio, inflamación, sangrado, infección, daño a dientes adyacentes, parestesia temporal o permanente de labio/mentón.
• Las alternativas terapéuticas disponibles.
• Los cuidados postoperatorios necesarios.

Doy mi consentimiento libre y voluntario para que el profesional proceda con el tratamiento indicado, y me comprometo a seguir las indicaciones postoperatorias.'),

('Extracción de Tercer Molar (Muela del Juicio)',
 N'Yo, el paciente abajo firmante, declaro haber sido informado/a sobre el procedimiento de EXTRACCIÓN DE TERCER MOLAR (MUELA DEL JUICIO) en Clínicas Alegría.

He sido informado/a de:
• La naturaleza del procedimiento: extracción quirúrgica del tercer molar bajo anestesia local, que puede requerir incisión, odontosección y/o alveoloplastia.
• Los riesgos específicos: trismus, alveolitis seca, parestesia del nervio dentario inferior o lingual (temporal o permanente), comunicación orosinusal, fractura mandibular (raro).
• El período de recuperación estimado: 5 a 10 días.
• Los cuidados postoperatorios: reposo, dieta blanda, evitar fumar y consumo de alcohol.

Doy mi consentimiento libre y voluntario para la realización del procedimiento.'),

('Endodoncia (Tratamiento de Conductos)',
 N'Yo, el paciente abajo firmante, declaro haber sido informado/a sobre el procedimiento de ENDODONCIA o TRATAMIENTO DE CONDUCTOS RADICULARES en Clínicas Alegría.

He sido informado/a de:
• La naturaleza del procedimiento: eliminación de la pulpa dental infectada o necrótica, limpieza, conformación y obturación de los conductos radiculares.
• La posible necesidad de varias sesiones.
• Los riesgos: fractura de instrumento dentro del conducto, perforación radicular, fracaso del tratamiento que podría requerir retratamiento o extracción.
• Que tras la endodoncia el diente puede requerir restauración o corona para protegerlo.

Doy mi consentimiento libre y voluntario para la realización del tratamiento.'),

('Implante Dental',
 N'Yo, el paciente abajo firmante, declaro haber sido informado/a sobre el procedimiento de COLOCACIÓN DE IMPLANTE DENTAL en Clínicas Alegría.

He sido informado/a de:
• La naturaleza del procedimiento: inserción quirúrgica de un tornillo de titanio en el hueso maxilar o mandibular para reemplazar la raíz dental ausente.
• Los riesgos: fallo de oseointegración, infección, daño a estructuras vecinas (nervio, seno maxilar), necesidad de injerto óseo previo.
• Que el proceso completo puede durar de 3 a 6 meses, incluyendo el período de osteointegración.
• Los factores que pueden afectar el pronóstico: tabaquismo, diabetes no controlada, higiene deficiente.

Doy mi consentimiento libre y voluntario para la realización del procedimiento.'),

('Blanqueamiento Dental',
 N'Yo, el paciente abajo firmante, declaro haber sido informado/a sobre el procedimiento de BLANQUEAMIENTO DENTAL en Clínicas Alegría.

He sido informado/a de:
• La naturaleza del procedimiento: aplicación de agentes blanqueadores (peróxido de carbamida o hidrógeno) sobre los dientes para aclarar su coloración.
• Los efectos secundarios posibles: sensibilidad dental transitoria, irritación gingival, resultados variables según el tipo de manchas.
• Que el resultado no es permanente y puede requerir mantenimiento.
• Que las restauraciones existentes (coronas, carillas) no responden al blanqueamiento.

Doy mi consentimiento libre y voluntario para la realización del tratamiento.'),

('Ortodoncia',
 N'Yo, el paciente abajo firmante, declaro haber sido informado/a sobre el tratamiento de ORTODONCIA en Clínicas Alegría.

He sido informado/a de:
• La naturaleza del tratamiento: uso de aparatos fijos o removibles para corregir la posición de los dientes y la relación de los maxilares.
• La duración estimada: generalmente 18 a 36 meses según la severidad del caso.
• Los riesgos: resorción radicular, descalcificación del esmalte por higiene deficiente, recidiva si no se usa retenedor.
• Mis responsabilidades: mantener una higiene oral estricta, asistir a controles periódicos, respetar las indicaciones dietéticas.

Doy mi consentimiento libre y voluntario para el inicio del tratamiento.'),

('Cirugía Oral Menor',
 N'Yo, el paciente abajo firmante, declaro haber sido informado/a sobre el procedimiento de CIRUGÍA ORAL MENOR que se me realizará en Clínicas Alegría.

He sido informado/a de:
• La naturaleza del procedimiento: cirugía en la cavidad oral bajo anestesia local (puede incluir biopsia, frenectomía, quistectomía, apicectomía u otro procedimiento indicado).
• Los riesgos: sangrado, infección, inflamación, cicatriz, daño a estructuras adyacentes.
• El período de recuperación estimado y los cuidados postoperatorios necesarios.
• Las alternativas terapéuticas disponibles.

Doy mi consentimiento libre y voluntario para la realización del procedimiento.'),

('Procedimiento General / Consulta',
 N'Yo, el paciente abajo firmante, declaro haber sido informado/a sobre el procedimiento o tratamiento que se me realizará en Clínicas Alegría.

He sido informado/a de:
• La naturaleza del procedimiento propuesto.
• Los riesgos y beneficios esperados.
• Las alternativas disponibles.
• Que tengo derecho a retirar este consentimiento en cualquier momento antes de la realización del procedimiento.

Doy mi consentimiento libre y voluntario para la atención y tratamiento indicados.');

CREATE TABLE consentimiento (
    id             INT IDENTITY(1,1) PRIMARY KEY,
    paciente_id    INT            NOT NULL,
    odontologo_id  INT            NOT NULL,
    tipo_id        INT            NOT NULL,
    cita_id        INT            NULL,
    fecha          DATETIME       NOT NULL DEFAULT GETDATE(),
    firma_base64   NVARCHAR(MAX)  NOT NULL,
    observaciones  NVARCHAR(1000) NULL,
    estado         VARCHAR(20)    NOT NULL DEFAULT 'FIRMADO',
    CONSTRAINT FK_consentimiento_paciente   FOREIGN KEY (paciente_id)   REFERENCES paciente(id),
    CONSTRAINT FK_consentimiento_odontologo FOREIGN KEY (odontologo_id) REFERENCES odontologo(id),
    CONSTRAINT FK_consentimiento_tipo       FOREIGN KEY (tipo_id)       REFERENCES consentimiento_tipo(id),
    CONSTRAINT FK_consentimiento_cita       FOREIGN KEY (cita_id)       REFERENCES cita(id)
);

CREATE INDEX IX_consentimiento_paciente   ON consentimiento(paciente_id);
CREATE INDEX IX_consentimiento_odontologo ON consentimiento(odontologo_id);

COMMIT;
-- ROLLBACK; ← descomentar si algo falla durante la ejecución
