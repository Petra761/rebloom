using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Rebloom.Api.Models;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Rebloom.Api.Data.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(name: "rebloom");

            migrationBuilder
                .AlterDatabase()
                .Annotation("Npgsql:Enum:rebloom.contaminacion", "NONE,POSSIBLE,VISIBLE")
                .Annotation("Npgsql:Enum:rebloom.decision_humana", "aceptada,corregida,descartada")
                .Annotation(
                    "Npgsql:Enum:rebloom.estado_entrega",
                    "entregada,rechazada_parcial,recibida"
                )
                .Annotation(
                    "Npgsql:Enum:rebloom.estado_incidencia",
                    "abierta,descartada,en_revision,resuelta"
                )
                .Annotation(
                    "Npgsql:Enum:rebloom.estado_lote",
                    "CLOSED,COLLECTED,DELIVERED,PARTIALLY_REJECTED,PUBLISHED,RECEIVED,RESERVED"
                )
                .Annotation(
                    "Npgsql:Enum:rebloom.estado_reserva",
                    "CANCELLED,COMPLETED,CONFIRMED,EXPIRED"
                )
                .Annotation("Npgsql:Enum:rebloom.estado_usuario", "activo,suspendido")
                .Annotation("Npgsql:Enum:rebloom.idioma", "en,es")
                .Annotation("Npgsql:Enum:rebloom.metodo_publicacion", "con_ia,sin_ia")
                .Annotation("Npgsql:Enum:rebloom.origen_cambio", "admin,app,sistema,sync_offline")
                .Annotation("Npgsql:Enum:rebloom.resultado_ia", "NEED_NEW_PHOTO,OK,UNRECOGNIZED")
                .Annotation(
                    "Npgsql:Enum:rebloom.rol_usuario",
                    "ADMIN,COLLECTION_CENTER,GENERATOR,RECYCLER"
                )
                .Annotation("Npgsql:Enum:rebloom.tipo_entrada_ia", "foto,texto")
                .Annotation(
                    "Npgsql:Enum:rebloom.tipo_incidencia",
                    "contaminado,contenido_no_coincide,informacion_privada,no_disponible,otro"
                )
                .Annotation("Npgsql:Enum:rebloom.tipo_organizacion", "centro_acopio,negocio")
                .Annotation("Npgsql:Enum:rebloom.unidad_cantidad", "BAG,BOX,KG,SACK")
                .Annotation("Npgsql:PostgresExtension:citext", ",,");

            migrationBuilder.CreateTable(
                name: "materiales",
                schema: "rebloom",
                columns: table => new
                {
                    codigo = table.Column<string>(type: "text", nullable: false),
                    es_comerciable = table.Column<bool>(type: "boolean", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    orden = table.Column<short>(type: "smallint", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_materiales", x => x.codigo);
                }
            );

            migrationBuilder.CreateTable(
                name: "zonas",
                schema: "rebloom",
                columns: table => new
                {
                    id = table
                        .Column<short>(type: "smallint", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    municipio = table.Column<string>(type: "text", nullable: false),
                    departamento = table.Column<string>(type: "text", nullable: false),
                    es_piloto = table.Column<bool>(type: "boolean", nullable: false),
                    activa = table.Column<bool>(type: "boolean", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_zonas", x => x.id);
                }
            );

            migrationBuilder.CreateTable(
                name: "casos_prueba_ia",
                schema: "rebloom",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    storage_key = table.Column<string>(type: "text", nullable: false),
                    material_real = table.Column<string>(type: "text", nullable: false),
                    contaminado_real = table.Column<bool>(type: "boolean", nullable: false),
                    etiquetado_por = table.Column<string>(type: "text", nullable: false),
                    notas = table.Column<string>(type: "text", nullable: true),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_casos_prueba_ia", x => x.id);
                    table.ForeignKey(
                        name: "fk_casos_prueba_ia_materiales_material_real",
                        column: x => x.material_real,
                        principalSchema: "rebloom",
                        principalTable: "materiales",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "usuarios",
                schema: "rebloom",
                columns: table => new
                {
                    id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false,
                        defaultValueSql: "gen_random_uuid()"
                    ),
                    rol = table.Column<RolUsuario>(type: "rebloom.rol_usuario", nullable: false),
                    nombre_visible = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "citext", nullable: false),
                    telefono = table.Column<string>(type: "text", nullable: true),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    idioma_preferido = table.Column<Idioma>(
                        type: "rebloom.idioma",
                        nullable: false
                    ),
                    estado = table.Column<EstadoUsuario>(
                        type: "rebloom.estado_usuario",
                        nullable: false
                    ),
                    zona_id = table.Column<short>(type: "smallint", nullable: true),
                    es_dato_prueba = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    actualizado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usuarios", x => x.id);
                    table.ForeignKey(
                        name: "fk_usuarios_zonas_zona_id",
                        column: x => x.zona_id,
                        principalSchema: "rebloom",
                        principalTable: "zonas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "resultados_prueba_ia",
                schema: "rebloom",
                columns: table => new
                {
                    id = table
                        .Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    caso_id = table.Column<int>(type: "integer", nullable: false),
                    metodo = table.Column<MetodoPublicacion>(
                        type: "rebloom.metodo_publicacion",
                        nullable: false
                    ),
                    participante = table.Column<string>(type: "text", nullable: false),
                    material_resultado = table.Column<string>(type: "text", nullable: true),
                    contaminado_resultado = table.Column<bool>(type: "boolean", nullable: true),
                    confianza = table.Column<decimal>(
                        type: "numeric(4,3)",
                        precision: 4,
                        scale: 3,
                        nullable: true
                    ),
                    usuario_corrigio = table.Column<bool>(type: "boolean", nullable: false),
                    tiempo_publicacion_ms = table.Column<int>(type: "integer", nullable: false),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_resultados_prueba_ia", x => x.id);
                    table.CheckConstraint(
                        "ck_resultados_confianza",
                        "confianza IS NULL OR confianza BETWEEN 0 AND 1"
                    );
                    table.CheckConstraint("ck_resultados_tiempo", "tiempo_publicacion_ms >= 0");
                    table.ForeignKey(
                        name: "fk_resultados_prueba_ia_casos_prueba_ia_caso_id",
                        column: x => x.caso_id,
                        principalSchema: "rebloom",
                        principalTable: "casos_prueba_ia",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_resultados_prueba_ia_materiales_material_resultado",
                        column: x => x.material_resultado,
                        principalSchema: "rebloom",
                        principalTable: "materiales",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "claves_idempotencia",
                schema: "rebloom",
                columns: table => new
                {
                    clave = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ruta = table.Column<string>(type: "text", nullable: false),
                    hash_cuerpo = table.Column<string>(type: "text", nullable: false),
                    estado_http = table.Column<short>(type: "smallint", nullable: false),
                    respuesta = table.Column<string>(type: "jsonb", nullable: true),
                    creada_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_claves_idempotencia", x => new { x.clave, x.usuario_id });
                    table.ForeignKey(
                        name: "fk_claves_idempotencia_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "fotos",
                schema: "rebloom",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    contenido = table.Column<byte[]>(type: "bytea", nullable: false),
                    mime_type = table.Column<string>(
                        type: "text",
                        nullable: false,
                        defaultValue: "image/jpeg"
                    ),
                    bytes = table.Column<int>(type: "integer", nullable: false),
                    oculta = table.Column<bool>(type: "boolean", nullable: false),
                    capturada_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    recibida_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fotos", x => x.id);
                    table.CheckConstraint("ck_fotos_bytes", "bytes > 0 AND bytes <= 2097152");
                    table.ForeignKey(
                        name: "fk_fotos_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "organizaciones",
                schema: "rebloom",
                columns: table => new
                {
                    id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false,
                        defaultValueSql: "gen_random_uuid()"
                    ),
                    tipo = table.Column<TipoOrganizacion>(
                        type: "rebloom.tipo_organizacion",
                        nullable: false
                    ),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    direccion = table.Column<string>(type: "text", nullable: true),
                    latitud = table.Column<decimal>(
                        type: "numeric(9,6)",
                        precision: 9,
                        scale: 6,
                        nullable: true
                    ),
                    longitud = table.Column<decimal>(
                        type: "numeric(9,6)",
                        precision: 9,
                        scale: 6,
                        nullable: true
                    ),
                    zona_id = table.Column<short>(type: "smallint", nullable: true),
                    horario_atencion = table.Column<string>(type: "text", nullable: true),
                    verificada = table.Column<bool>(type: "boolean", nullable: false),
                    verificada_por = table.Column<Guid>(type: "uuid", nullable: true),
                    verificada_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true
                    ),
                    es_dato_prueba = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    actualizado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organizaciones", x => x.id);
                    table.CheckConstraint(
                        "ck_organizaciones_latitud",
                        "latitud IS NULL OR latitud BETWEEN -90 AND 90"
                    );
                    table.CheckConstraint(
                        "ck_organizaciones_longitud",
                        "longitud IS NULL OR longitud BETWEEN -180 AND 180"
                    );
                    table.ForeignKey(
                        name: "fk_organizaciones_usuarios_verificada_por",
                        column: x => x.verificada_por,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_organizaciones_zonas_zona_id",
                        column: x => x.zona_id,
                        principalSchema: "rebloom",
                        principalTable: "zonas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "clasificaciones_ia",
                schema: "rebloom",
                columns: table => new
                {
                    id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false,
                        defaultValueSql: "gen_random_uuid()"
                    ),
                    solicitado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    foto_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tipo_entrada = table.Column<TipoEntradaIa>(
                        type: "rebloom.tipo_entrada_ia",
                        nullable: false
                    ),
                    texto_entrada = table.Column<string>(type: "text", nullable: true),
                    idioma_solicitud = table.Column<Idioma>(
                        type: "rebloom.idioma",
                        nullable: false
                    ),
                    resultado = table.Column<ResultadoIa>(
                        type: "rebloom.resultado_ia",
                        nullable: false
                    ),
                    material_propuesto = table.Column<string>(type: "text", nullable: false),
                    contaminacion = table.Column<Contaminacion>(
                        type: "rebloom.contaminacion",
                        nullable: true
                    ),
                    confianza = table.Column<decimal>(
                        type: "numeric(4,3)",
                        precision: 4,
                        scale: 3,
                        nullable: true
                    ),
                    estado_visual = table.Column<string>(type: "text", nullable: true),
                    observaciones = table.Column<List<string>>(type: "text[]", nullable: false),
                    recomendacion = table.Column<string>(type: "text", nullable: true),
                    proveedor_modelo = table.Column<string>(type: "text", nullable: false),
                    respuesta_cruda = table.Column<string>(type: "jsonb", nullable: true),
                    latencia_ms = table.Column<int>(type: "integer", nullable: true),
                    decision = table.Column<DecisionHumana>(
                        type: "rebloom.decision_humana",
                        nullable: true
                    ),
                    material_confirmado = table.Column<string>(type: "text", nullable: true),
                    decidido_por = table.Column<Guid>(type: "uuid", nullable: true),
                    decidido_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true
                    ),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clasificaciones_ia", x => x.id);
                    table.CheckConstraint(
                        "ck_clasificaciones_confianza",
                        "confianza IS NULL OR confianza BETWEEN 0 AND 1"
                    );
                    table.CheckConstraint(
                        "ck_clasificaciones_corregida",
                        "decision IS DISTINCT FROM 'corregida' OR material_confirmado IS DISTINCT FROM material_propuesto"
                    );
                    table.CheckConstraint(
                        "ck_clasificaciones_entrada",
                        "foto_id IS NOT NULL OR texto_entrada IS NOT NULL"
                    );
                    table.ForeignKey(
                        name: "fk_clasificaciones_ia_fotos_foto_id",
                        column: x => x.foto_id,
                        principalSchema: "rebloom",
                        principalTable: "fotos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull
                    );
                    table.ForeignKey(
                        name: "fk_clasificaciones_ia_materiales_material_confirmado",
                        column: x => x.material_confirmado,
                        principalSchema: "rebloom",
                        principalTable: "materiales",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_clasificaciones_ia_materiales_material_propuesto",
                        column: x => x.material_propuesto,
                        principalSchema: "rebloom",
                        principalTable: "materiales",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_clasificaciones_ia_usuarios_decidido_por",
                        column: x => x.decidido_por,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_clasificaciones_ia_usuarios_solicitado_por",
                        column: x => x.solicitado_por,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "miembros_organizacion",
                schema: "rebloom",
                columns: table => new
                {
                    organizacion_id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    es_responsable = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_miembros_organizacion", x => new
                    {
                        x.organizacion_id,
                        x.usuario_id,
                    });
                    table.ForeignKey(
                        name: "fk_miembros_organizacion_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalSchema: "rebloom",
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "fk_miembros_organizacion_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "precios_centro",
                schema: "rebloom",
                columns: table => new
                {
                    id = table
                        .Column<long>(type: "bigint", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    centro_id = table.Column<Guid>(type: "uuid", nullable: false),
                    material_codigo = table.Column<string>(type: "text", nullable: false),
                    precio_por_kg = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: false
                    ),
                    moneda = table.Column<string>(
                        type: "char(3)",
                        nullable: false,
                        defaultValue: "BOB"
                    ),
                    calidad_requerida = table.Column<string>(type: "text", nullable: false),
                    cantidad_minima_kg = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: false
                    ),
                    fuente = table.Column<string>(type: "text", nullable: false),
                    vigente_desde = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    vigente_hasta = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true
                    ),
                    publicado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    es_dato_prueba = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_precios_centro", x => x.id);
                    table.CheckConstraint("ck_precios_minimo", "cantidad_minima_kg >= 0");
                    table.CheckConstraint("ck_precios_precio", "precio_por_kg >= 0");
                    table.ForeignKey(
                        name: "fk_precios_centro_materiales_material_codigo",
                        column: x => x.material_codigo,
                        principalSchema: "rebloom",
                        principalTable: "materiales",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_precios_centro_organizaciones_centro_id",
                        column: x => x.centro_id,
                        principalSchema: "rebloom",
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_precios_centro_usuarios_publicado_por",
                        column: x => x.publicado_por,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "lotes",
                schema: "rebloom",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    organizacion_id = table.Column<Guid>(type: "uuid", nullable: false),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    foto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    clasificacion_id = table.Column<Guid>(type: "uuid", nullable: true),
                    estado = table.Column<EstadoLote>(type: "rebloom.estado_lote", nullable: false),
                    material_codigo = table.Column<string>(type: "text", nullable: false),
                    contaminacion = table.Column<Contaminacion>(
                        type: "rebloom.contaminacion",
                        nullable: false
                    ),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    recomendacion_preparacion = table.Column<string>(type: "text", nullable: true),
                    metodo_publicacion = table.Column<MetodoPublicacion>(
                        type: "rebloom.metodo_publicacion",
                        nullable: false
                    ),
                    cantidad_declarada = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: false
                    ),
                    unidad_declarada = table.Column<UnidadCantidad>(
                        type: "rebloom.unidad_cantidad",
                        nullable: false
                    ),
                    peso_declarado_kg = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: true
                    ),
                    latitud_aprox = table.Column<decimal>(
                        type: "numeric(7,4)",
                        precision: 7,
                        scale: 4,
                        nullable: false
                    ),
                    longitud_aprox = table.Column<decimal>(
                        type: "numeric(7,4)",
                        precision: 7,
                        scale: 4,
                        nullable: false
                    ),
                    zona_id = table.Column<short>(type: "smallint", nullable: true),
                    es_dato_prueba = table.Column<bool>(type: "boolean", nullable: false),
                    publicado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    creado_en_cliente = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true
                    ),
                    actualizado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    version = table.Column<int>(type: "integer", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lotes", x => x.id);
                    table.CheckConstraint("ck_lotes_cantidad", "cantidad_declarada > 0");
                    table.CheckConstraint("ck_lotes_latitud", "latitud_aprox BETWEEN -90 AND 90");
                    table.CheckConstraint(
                        "ck_lotes_longitud",
                        "longitud_aprox BETWEEN -180 AND 180"
                    );
                    table.CheckConstraint(
                        "ck_lotes_peso",
                        "peso_declarado_kg IS NULL OR peso_declarado_kg > 0"
                    );
                    table.ForeignKey(
                        name: "fk_lotes_clasificaciones_ia_clasificacion_id",
                        column: x => x.clasificacion_id,
                        principalSchema: "rebloom",
                        principalTable: "clasificaciones_ia",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_lotes_fotos_foto_id",
                        column: x => x.foto_id,
                        principalSchema: "rebloom",
                        principalTable: "fotos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_lotes_materiales_material_codigo",
                        column: x => x.material_codigo,
                        principalSchema: "rebloom",
                        principalTable: "materiales",
                        principalColumn: "codigo",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_lotes_organizaciones_organizacion_id",
                        column: x => x.organizacion_id,
                        principalSchema: "rebloom",
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_lotes_usuarios_creado_por",
                        column: x => x.creado_por,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_lotes_zonas_zona_id",
                        column: x => x.zona_id,
                        principalSchema: "rebloom",
                        principalTable: "zonas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "historial_estados_lote",
                schema: "rebloom",
                columns: table => new
                {
                    id = table
                        .Column<long>(type: "bigint", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    lote_id = table.Column<Guid>(type: "uuid", nullable: false),
                    estado_anterior = table.Column<EstadoLote>(
                        type: "rebloom.estado_lote",
                        nullable: true
                    ),
                    estado_nuevo = table.Column<EstadoLote>(
                        type: "rebloom.estado_lote",
                        nullable: false
                    ),
                    cambiado_por = table.Column<Guid>(type: "uuid", nullable: true),
                    origen = table.Column<OrigenCambio>(
                        type: "rebloom.origen_cambio",
                        nullable: false
                    ),
                    detalle = table.Column<string>(type: "text", nullable: true),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_historial_estados_lote", x => x.id);
                    table.ForeignKey(
                        name: "fk_historial_estados_lote_lotes_lote_id",
                        column: x => x.lote_id,
                        principalSchema: "rebloom",
                        principalTable: "lotes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "fk_historial_estados_lote_usuarios_cambiado_por",
                        column: x => x.cambiado_por,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "reservas",
                schema: "rebloom",
                columns: table => new
                {
                    id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false,
                        defaultValueSql: "gen_random_uuid()"
                    ),
                    lote_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reciclador_id = table.Column<Guid>(type: "uuid", nullable: false),
                    estado = table.Column<EstadoReserva>(
                        type: "rebloom.estado_reserva",
                        nullable: false
                    ),
                    confirmada_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    expira_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false
                    ),
                    finalizada_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true
                    ),
                    motivo_cancelacion = table.Column<string>(type: "text", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reservas", x => x.id);
                    table.CheckConstraint("ck_reservas_expira", "expira_en > confirmada_en");
                    table.ForeignKey(
                        name: "fk_reservas_lotes_lote_id",
                        column: x => x.lote_id,
                        principalSchema: "rebloom",
                        principalTable: "lotes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_reservas_usuarios_reciclador_id",
                        column: x => x.reciclador_id,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "ubicaciones_lote",
                schema: "rebloom",
                columns: table => new
                {
                    lote_id = table.Column<Guid>(type: "uuid", nullable: false),
                    latitud = table.Column<decimal>(
                        type: "numeric(9,6)",
                        precision: 9,
                        scale: 6,
                        nullable: false
                    ),
                    longitud = table.Column<decimal>(
                        type: "numeric(9,6)",
                        precision: 9,
                        scale: 6,
                        nullable: false
                    ),
                    referencia = table.Column<string>(type: "text", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ubicaciones_lote", x => x.lote_id);
                    table.CheckConstraint("ck_ubicaciones_latitud", "latitud BETWEEN -90 AND 90");
                    table.CheckConstraint(
                        "ck_ubicaciones_longitud",
                        "longitud BETWEEN -180 AND 180"
                    );
                    table.ForeignKey(
                        name: "fk_ubicaciones_lote_lotes_lote_id",
                        column: x => x.lote_id,
                        principalSchema: "rebloom",
                        principalTable: "lotes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "incidencias",
                schema: "rebloom",
                columns: table => new
                {
                    id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false,
                        defaultValueSql: "gen_random_uuid()"
                    ),
                    lote_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reserva_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reportado_por = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<TipoIncidencia>(
                        type: "rebloom.tipo_incidencia",
                        nullable: false
                    ),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    estado = table.Column<EstadoIncidencia>(
                        type: "rebloom.estado_incidencia",
                        nullable: false
                    ),
                    resuelta_por = table.Column<Guid>(type: "uuid", nullable: true),
                    resolucion = table.Column<string>(type: "text", nullable: true),
                    creado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    resuelta_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_incidencias", x => x.id);
                    table.ForeignKey(
                        name: "fk_incidencias_lotes_lote_id",
                        column: x => x.lote_id,
                        principalSchema: "rebloom",
                        principalTable: "lotes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_incidencias_reservas_reserva_id",
                        column: x => x.reserva_id,
                        principalSchema: "rebloom",
                        principalTable: "reservas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_incidencias_usuarios_reportado_por",
                        column: x => x.reportado_por,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_incidencias_usuarios_resuelta_por",
                        column: x => x.resuelta_por,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "recogidas",
                schema: "rebloom",
                columns: table => new
                {
                    id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false,
                        defaultValueSql: "gen_random_uuid()"
                    ),
                    reserva_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lote_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reciclador_id = table.Column<Guid>(type: "uuid", nullable: false),
                    peso_recogido_kg = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: true
                    ),
                    peso_fue_medido = table.Column<bool>(type: "boolean", nullable: false),
                    notas = table.Column<string>(type: "text", nullable: true),
                    recogido_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    sincronizado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_recogidas", x => x.id);
                    table.CheckConstraint(
                        "ck_recogidas_medido",
                        "NOT peso_fue_medido OR peso_recogido_kg IS NOT NULL"
                    );
                    table.CheckConstraint(
                        "ck_recogidas_peso",
                        "peso_recogido_kg IS NULL OR peso_recogido_kg >= 0"
                    );
                    table.ForeignKey(
                        name: "fk_recogidas_lotes_lote_id",
                        column: x => x.lote_id,
                        principalSchema: "rebloom",
                        principalTable: "lotes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_recogidas_reservas_reserva_id",
                        column: x => x.reserva_id,
                        principalSchema: "rebloom",
                        principalTable: "reservas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_recogidas_usuarios_reciclador_id",
                        column: x => x.reciclador_id,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "entregas",
                schema: "rebloom",
                columns: table => new
                {
                    id = table.Column<Guid>(
                        type: "uuid",
                        nullable: false,
                        defaultValueSql: "gen_random_uuid()"
                    ),
                    lote_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recogida_id = table.Column<Guid>(type: "uuid", nullable: false),
                    centro_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reciclador_id = table.Column<Guid>(type: "uuid", nullable: false),
                    estado = table.Column<EstadoEntrega>(
                        type: "rebloom.estado_entrega",
                        nullable: false
                    ),
                    entregado_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false,
                        defaultValueSql: "now()"
                    ),
                    peso_recibido_kg = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: true
                    ),
                    peso_aceptado_kg = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: true
                    ),
                    peso_rechazado_kg = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: true
                    ),
                    motivo_rechazo = table.Column<string>(type: "text", nullable: true),
                    precio_por_kg_aplicado = table.Column<decimal>(
                        type: "numeric(10,2)",
                        precision: 10,
                        scale: 2,
                        nullable: true
                    ),
                    precio_aplicado_id = table.Column<long>(type: "bigint", nullable: true),
                    valor_referencial_bob = table.Column<decimal>(
                        type: "numeric(12,2)",
                        precision: 12,
                        scale: 2,
                        nullable: true
                    ),
                    recibido_por = table.Column<Guid>(type: "uuid", nullable: true),
                    recibido_en = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_entregas", x => x.id);
                    table.CheckConstraint(
                        "ck_entregas_estado",
                        "(estado <> 'recibida' OR peso_rechazado_kg = 0) AND (estado <> 'rechazada_parcial' OR peso_rechazado_kg > 0)"
                    );
                    table.CheckConstraint(
                        "ck_entregas_motivo",
                        "COALESCE(peso_rechazado_kg, 0) = 0 OR (motivo_rechazo IS NOT NULL AND btrim(motivo_rechazo) <> '')"
                    );
                    table.CheckConstraint(
                        "ck_entregas_pesos",
                        "estado = 'entregada' OR (peso_recibido_kg IS NOT NULL AND peso_aceptado_kg IS NOT NULL AND peso_rechazado_kg IS NOT NULL AND peso_aceptado_kg >= 0 AND peso_rechazado_kg >= 0 AND peso_aceptado_kg + peso_rechazado_kg = peso_recibido_kg)"
                    );
                    table.ForeignKey(
                        name: "fk_entregas_lotes_lote_id",
                        column: x => x.lote_id,
                        principalSchema: "rebloom",
                        principalTable: "lotes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_entregas_organizaciones_centro_id",
                        column: x => x.centro_id,
                        principalSchema: "rebloom",
                        principalTable: "organizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_entregas_precios_centro_precio_aplicado_id",
                        column: x => x.precio_aplicado_id,
                        principalSchema: "rebloom",
                        principalTable: "precios_centro",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_entregas_recogidas_recogida_id",
                        column: x => x.recogida_id,
                        principalSchema: "rebloom",
                        principalTable: "recogidas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_entregas_usuarios_recibido_por",
                        column: x => x.recibido_por,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "fk_entregas_usuarios_reciclador_id",
                        column: x => x.reciclador_id,
                        principalSchema: "rebloom",
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.InsertData(
                schema: "rebloom",
                table: "materiales",
                columns: new[] { "codigo", "activo", "es_comerciable", "orden" },
                values: new object[,]
                {
                    { "CARDBOARD", true, true, (short)2 },
                    { "CONTAMINATED", true, false, (short)4 },
                    { "MIXED", true, false, (short)3 },
                    { "PET", true, true, (short)1 },
                    { "UNKNOWN", true, false, (short)5 },
                }
            );

            migrationBuilder.CreateIndex(
                name: "ix_casos_prueba_ia_material_real",
                schema: "rebloom",
                table: "casos_prueba_ia",
                column: "material_real"
            );

            migrationBuilder.CreateIndex(
                name: "ix_casos_prueba_ia_storage_key",
                schema: "rebloom",
                table: "casos_prueba_ia",
                column: "storage_key",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_clasificaciones_ia_decidido_por",
                schema: "rebloom",
                table: "clasificaciones_ia",
                column: "decidido_por"
            );

            migrationBuilder.CreateIndex(
                name: "ix_clasificaciones_ia_foto_id",
                schema: "rebloom",
                table: "clasificaciones_ia",
                column: "foto_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_clasificaciones_ia_material_confirmado",
                schema: "rebloom",
                table: "clasificaciones_ia",
                column: "material_confirmado"
            );

            migrationBuilder.CreateIndex(
                name: "ix_clasificaciones_ia_material_propuesto",
                schema: "rebloom",
                table: "clasificaciones_ia",
                column: "material_propuesto"
            );

            migrationBuilder.CreateIndex(
                name: "ix_clasificaciones_ia_solicitado_por",
                schema: "rebloom",
                table: "clasificaciones_ia",
                column: "solicitado_por"
            );

            migrationBuilder.CreateIndex(
                name: "idx_claves_vencimiento",
                schema: "rebloom",
                table: "claves_idempotencia",
                column: "creada_en"
            );

            migrationBuilder.CreateIndex(
                name: "ix_claves_idempotencia_usuario_id",
                schema: "rebloom",
                table: "claves_idempotencia",
                column: "usuario_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_entregas_centro_id_estado",
                schema: "rebloom",
                table: "entregas",
                columns: new[] { "centro_id", "estado" }
            );

            migrationBuilder.CreateIndex(
                name: "ix_entregas_lote_id",
                schema: "rebloom",
                table: "entregas",
                column: "lote_id",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_entregas_precio_aplicado_id",
                schema: "rebloom",
                table: "entregas",
                column: "precio_aplicado_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_entregas_recibido_por",
                schema: "rebloom",
                table: "entregas",
                column: "recibido_por"
            );

            migrationBuilder.CreateIndex(
                name: "ix_entregas_reciclador_id",
                schema: "rebloom",
                table: "entregas",
                column: "reciclador_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_entregas_recogida_id",
                schema: "rebloom",
                table: "entregas",
                column: "recogida_id",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_fotos_usuario_id",
                schema: "rebloom",
                table: "fotos",
                column: "usuario_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_historial_estados_lote_cambiado_por",
                schema: "rebloom",
                table: "historial_estados_lote",
                column: "cambiado_por"
            );

            migrationBuilder.CreateIndex(
                name: "ix_historial_estados_lote_lote_id",
                schema: "rebloom",
                table: "historial_estados_lote",
                column: "lote_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_incidencias_lote_id",
                schema: "rebloom",
                table: "incidencias",
                column: "lote_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_incidencias_reportado_por",
                schema: "rebloom",
                table: "incidencias",
                column: "reportado_por"
            );

            migrationBuilder.CreateIndex(
                name: "ix_incidencias_reserva_id",
                schema: "rebloom",
                table: "incidencias",
                column: "reserva_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_incidencias_resuelta_por",
                schema: "rebloom",
                table: "incidencias",
                column: "resuelta_por"
            );

            migrationBuilder.CreateIndex(
                name: "idx_lotes_disponibles",
                schema: "rebloom",
                table: "lotes",
                columns: new[] { "zona_id", "material_codigo" },
                filter: "estado = 'PUBLISHED'"
            );

            migrationBuilder.CreateIndex(
                name: "idx_lotes_org",
                schema: "rebloom",
                table: "lotes",
                columns: new[] { "organizacion_id", "estado" }
            );

            migrationBuilder.CreateIndex(
                name: "idx_lotes_sync",
                schema: "rebloom",
                table: "lotes",
                column: "actualizado_en"
            );

            migrationBuilder.CreateIndex(
                name: "ix_lotes_clasificacion_id",
                schema: "rebloom",
                table: "lotes",
                column: "clasificacion_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_lotes_creado_por",
                schema: "rebloom",
                table: "lotes",
                column: "creado_por"
            );

            migrationBuilder.CreateIndex(
                name: "ix_lotes_foto_id",
                schema: "rebloom",
                table: "lotes",
                column: "foto_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_lotes_material_codigo",
                schema: "rebloom",
                table: "lotes",
                column: "material_codigo"
            );

            migrationBuilder.CreateIndex(
                name: "ix_miembros_organizacion_usuario_id",
                schema: "rebloom",
                table: "miembros_organizacion",
                column: "usuario_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_organizaciones_tipo",
                schema: "rebloom",
                table: "organizaciones",
                column: "tipo"
            );

            migrationBuilder.CreateIndex(
                name: "ix_organizaciones_verificada_por",
                schema: "rebloom",
                table: "organizaciones",
                column: "verificada_por"
            );

            migrationBuilder.CreateIndex(
                name: "ix_organizaciones_zona_id",
                schema: "rebloom",
                table: "organizaciones",
                column: "zona_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_precios_centro_material_codigo",
                schema: "rebloom",
                table: "precios_centro",
                column: "material_codigo"
            );

            migrationBuilder.CreateIndex(
                name: "ix_precios_centro_publicado_por",
                schema: "rebloom",
                table: "precios_centro",
                column: "publicado_por"
            );

            migrationBuilder.CreateIndex(
                name: "uq_precio_vigente",
                schema: "rebloom",
                table: "precios_centro",
                columns: new[] { "centro_id", "material_codigo" },
                unique: true,
                filter: "vigente_hasta IS NULL"
            );

            migrationBuilder.CreateIndex(
                name: "ix_recogidas_lote_id",
                schema: "rebloom",
                table: "recogidas",
                column: "lote_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_recogidas_reciclador_id",
                schema: "rebloom",
                table: "recogidas",
                column: "reciclador_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_recogidas_reserva_id",
                schema: "rebloom",
                table: "recogidas",
                column: "reserva_id",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_reservas_reciclador_id_estado",
                schema: "rebloom",
                table: "reservas",
                columns: new[] { "reciclador_id", "estado" }
            );

            migrationBuilder.CreateIndex(
                name: "uq_reserva_activa_por_lote",
                schema: "rebloom",
                table: "reservas",
                column: "lote_id",
                unique: true,
                filter: "estado = 'CONFIRMED'"
            );

            migrationBuilder.CreateIndex(
                name: "ix_resultados_prueba_ia_caso_id_metodo_participante",
                schema: "rebloom",
                table: "resultados_prueba_ia",
                columns: new[] { "caso_id", "metodo", "participante" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_resultados_prueba_ia_material_resultado",
                schema: "rebloom",
                table: "resultados_prueba_ia",
                column: "material_resultado"
            );

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_email",
                schema: "rebloom",
                table: "usuarios",
                column: "email",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_zona_id",
                schema: "rebloom",
                table: "usuarios",
                column: "zona_id"
            );

            migrationBuilder.CreateIndex(
                name: "ix_zonas_departamento_municipio_nombre",
                schema: "rebloom",
                table: "zonas",
                columns: new[] { "departamento", "municipio", "nombre" },
                unique: true
            );

            // Triggers de docs/arquitectura/explicacion-base-de-datos.md, sección 9.
            // Las funciones reservar_lote/expirar_reservas y las vistas llegan con las partes que las usan.
            migrationBuilder.Sql(
                """
                CREATE OR REPLACE FUNCTION rebloom.tocar_actualizado_en() RETURNS trigger
                LANGUAGE plpgsql AS $$
                BEGIN
                    NEW.actualizado_en := now();
                    RETURN NEW;
                END;
                $$;

                CREATE TRIGGER trg_usuarios_actualizado_en BEFORE UPDATE ON rebloom.usuarios
                    FOR EACH ROW EXECUTE FUNCTION rebloom.tocar_actualizado_en();
                CREATE TRIGGER trg_organizaciones_actualizado_en BEFORE UPDATE ON rebloom.organizaciones
                    FOR EACH ROW EXECUTE FUNCTION rebloom.tocar_actualizado_en();
                CREATE TRIGGER trg_lotes_actualizado_en BEFORE UPDATE ON rebloom.lotes
                    FOR EACH ROW EXECUTE FUNCTION rebloom.tocar_actualizado_en();

                -- Solo un negocio publica lotes; solo un centro de acopio publica precios y recibe entregas.
                CREATE OR REPLACE FUNCTION rebloom.validar_tipo_organizacion() RETURNS trigger
                LANGUAGE plpgsql AS $$
                DECLARE
                    tipo_esperado rebloom.tipo_organizacion;
                    organizacion uuid;
                    tipo_actual rebloom.tipo_organizacion;
                BEGIN
                    IF TG_TABLE_NAME = 'lotes' THEN
                        tipo_esperado := 'negocio';
                        organizacion := NEW.organizacion_id;
                    ELSE
                        tipo_esperado := 'centro_acopio';
                        organizacion := NEW.centro_id;
                    END IF;

                    SELECT tipo INTO tipo_actual FROM rebloom.organizaciones WHERE id = organizacion;

                    IF tipo_actual IS DISTINCT FROM tipo_esperado THEN
                        RAISE EXCEPTION 'La organización % no es de tipo %', organizacion, tipo_esperado
                            USING ERRCODE = 'check_violation';
                    END IF;
                    RETURN NEW;
                END;
                $$;

                CREATE TRIGGER trg_lotes_tipo_organizacion BEFORE INSERT OR UPDATE OF organizacion_id ON rebloom.lotes
                    FOR EACH ROW EXECUTE FUNCTION rebloom.validar_tipo_organizacion();
                CREATE TRIGGER trg_precios_tipo_organizacion BEFORE INSERT OR UPDATE OF centro_id ON rebloom.precios_centro
                    FOR EACH ROW EXECUTE FUNCTION rebloom.validar_tipo_organizacion();
                CREATE TRIGGER trg_entregas_tipo_organizacion BEFORE INSERT OR UPDATE OF centro_id ON rebloom.entregas
                    FOR EACH ROW EXECUTE FUNCTION rebloom.validar_tipo_organizacion();
                """
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Las tablas se llevan sus triggers; las funciones se borran aparte.
            migrationBuilder.Sql(
                """
                DROP FUNCTION IF EXISTS rebloom.validar_tipo_organizacion() CASCADE;
                DROP FUNCTION IF EXISTS rebloom.tocar_actualizado_en() CASCADE;
                """
            );

            migrationBuilder.DropTable(name: "claves_idempotencia", schema: "rebloom");

            migrationBuilder.DropTable(name: "entregas", schema: "rebloom");

            migrationBuilder.DropTable(name: "historial_estados_lote", schema: "rebloom");

            migrationBuilder.DropTable(name: "incidencias", schema: "rebloom");

            migrationBuilder.DropTable(name: "miembros_organizacion", schema: "rebloom");

            migrationBuilder.DropTable(name: "resultados_prueba_ia", schema: "rebloom");

            migrationBuilder.DropTable(name: "ubicaciones_lote", schema: "rebloom");

            migrationBuilder.DropTable(name: "precios_centro", schema: "rebloom");

            migrationBuilder.DropTable(name: "recogidas", schema: "rebloom");

            migrationBuilder.DropTable(name: "casos_prueba_ia", schema: "rebloom");

            migrationBuilder.DropTable(name: "reservas", schema: "rebloom");

            migrationBuilder.DropTable(name: "lotes", schema: "rebloom");

            migrationBuilder.DropTable(name: "clasificaciones_ia", schema: "rebloom");

            migrationBuilder.DropTable(name: "organizaciones", schema: "rebloom");

            migrationBuilder.DropTable(name: "fotos", schema: "rebloom");

            migrationBuilder.DropTable(name: "materiales", schema: "rebloom");

            migrationBuilder.DropTable(name: "usuarios", schema: "rebloom");

            migrationBuilder.DropTable(name: "zonas", schema: "rebloom");
        }
    }
}
