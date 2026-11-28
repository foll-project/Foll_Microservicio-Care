@bdd @care @contract
Feature: Ocho funcionalidades de Care
  Escenarios aislados sin dependencias de infraestructura externa.

  # POST /api/care/patients
  @function_1 @http
  Scenario Outline: Crear paciente y traducir rechazo de aplicacion
    Given la funcionalidad "crear-paciente" en el contexto "<contexto>"
    When ejecuto la funcionalidad
    Then el resultado es "<resultado>"
    And se verifica el contrato y las interacciones

    Examples:
      | contexto | resultado |
      | aplicacion acepta crear paciente | 200 |
      | aplicacion rechaza crear paciente | 400 |

  # GET /api/care/patients/{id}
  @function_2 @http
  Scenario Outline: Consultar paciente existente o ausente
    Given la funcionalidad "consultar-paciente" en el contexto "<contexto>"
    When ejecuto la funcionalidad
    Then el resultado es "<resultado>"
    And se verifica el contrato y las interacciones

    Examples:
      | contexto | resultado |
      | paciente existente | 200 |
      | paciente inexistente | 404 |

  # PUT /api/care/patients/{id}
  @function_3 @http
  Scenario Outline: Actualizar datos y preservar identidad del actor
    Given la funcionalidad "actualizar-paciente" en el contexto "<contexto>"
    When ejecuto la funcionalidad
    Then el resultado es "<resultado>"
    And se verifica el contrato y las interacciones

    Examples:
      | contexto | resultado |
      | aplicacion acepta actualizar paciente | 200 |
      | aplicacion rechaza actualizar paciente | 400 |

  # PUT /api/care/patients/{id}/guard-shift
  @function_4 @http
  Scenario Outline: Asignar turno de cuidado y traducir rechazo
    Given la funcionalidad "asignar-turno" en el contexto "<contexto>"
    When ejecuto la funcionalidad
    Then el resultado es "<resultado>"
    And se verifica el contrato y las interacciones

    Examples:
      | contexto | resultado |
      | aplicacion acepta asignar turno | 200 |
      | aplicacion rechaza asignar turno | 400 |

  # DELETE /api/care/patients/{id}
  @function_5 @http
  Scenario Outline: Eliminar paciente y traducir falta de autorizacion
    Given la funcionalidad "eliminar-paciente" en el contexto "<contexto>"
    When ejecuto la funcionalidad
    Then el resultado es "<resultado>"
    And se verifica el contrato y las interacciones

    Examples:
      | contexto | resultado |
      | aplicacion autoriza eliminar paciente | 204 |
      | aplicacion deniega eliminar paciente | 403 |

  # POST /api/care/patients/{dni}/invitations
  @function_6 @http
  Scenario Outline: Crear invitacion con DNI y vencimiento
    Given la funcionalidad "crear-invitacion" en el contexto "<contexto>"
    When ejecuto la funcionalidad
    Then el resultado es "<resultado>"
    And se verifica el contrato y las interacciones

    Examples:
      | contexto | resultado |
      | aplicacion acepta crear invitacion | 200 |
      | aplicacion rechaza crear invitacion | 400 |

  # POST /api/care/invitations/{invitationId}/accept
  @function_7 @http
  Scenario Outline: Aceptar invitacion con identidad del JWT
    Given la funcionalidad "aceptar-invitacion" en el contexto "<contexto>"
    When ejecuto la funcionalidad
    Then el resultado es "<resultado>"
    And se verifica el contrato y las interacciones

    Examples:
      | contexto | resultado |
      | aplicacion acepta invitacion | 200 |
      | aplicacion rechaza aceptacion | 400 |

  # POST /api/care/invitations/{invitationId}/reject
  @function_8 @http
  Scenario Outline: Rechazar invitacion con identidad del JWT
    Given la funcionalidad "rechazar-invitacion" en el contexto "<contexto>"
    When ejecuto la funcionalidad
    Then el resultado es "<resultado>"
    And se verifica el contrato y las interacciones

    Examples:
      | contexto | resultado |
      | aplicacion permite rechazar invitacion | 200 |
      | aplicacion deniega rechazar invitacion | 400 |

