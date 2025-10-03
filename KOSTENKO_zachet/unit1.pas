unit MainUnit;

{$mode objfpc}{$H+}

interface

uses
  Classes, SysUtils, Forms, Controls, Graphics, Dialogs, DBGrids, StdCtrls,
  ZConnection, ZDataset, DB, TabNotebook;

type
  TMainForm = class(TForm)
    ZConnection: TZConnection;
    ToolsQuery: TZQuery;
    ClientsQuery: TZQuery;
    RentalsQuery: TZQuery;
    ToolsDataSource: TDataSource;
    ClientsDataSource: TDataSource;
    RentalsDataSource: TDataSource;
    ToolsGrid: TDBGrid;
    ClientsGrid: TDBGrid;
    RentalsGrid: TDBGrid;
    TabNotebook: TTabNotebook;
    Label1: TLabel;
    Label2: TLabel;
    Label3: TLabel;
    procedure FormCreate(Sender: TObject);
  private
    { private declarations }
  public
    { public declarations }
  end;

var
  MainForm: TMainForm;

implementation

{$R *.lfm}

procedure TMainForm.FormCreate(Sender: TObject);
begin
  try
    // Настройка подключения к базе данных Firebird
    ZConnection.Database := 'C:\BASE\Иванов_ИИ_zachet\TOOL_RENTAL.FDB';
    ZConnection.User := 'SYSDBA';
    ZConnection.Password := 'masterkey';
    ZConnection.Protocol := 'firebird-2.5';
    ZConnection.Connected := True;

    // Подключение инструментов
    ToolsQuery.Connection := ZConnection;
    ToolsQuery.SQL.Text := 'SELECT * FROM ELECTRIC_TOOLS';
    ToolsQuery.Active := True;

    // Подключение клиентов
    ClientsQuery.Connection := ZConnection;
    ClientsQuery.SQL.Text := 'SELECT * FROM CLIENTS';
    ClientsQuery.Active := True;

    // Подключение аренды
    RentalsQuery.Connection := ZConnection;
    RentalsQuery.SQL.Text := 'SELECT * FROM RENTALS';
    RentalsQuery.Active := True;

    // Подключение DataSource к DBGrid
    ToolsDataSource.DataSet := ToolsQuery;
    ToolsGrid.DataSource := ToolsDataSource;

    ClientsDataSource.DataSet := ClientsQuery;
    ClientsGrid.DataSource := ClientsDataSource;

    RentalsDataSource.DataSet := RentalsQuery;
    RentalsGrid.DataSource := RentalsDataSource;

    // Настройка заголовков
    Caption := 'Система аренды электроинструментов';

  except
    on E: Exception do
      ShowMessage('Ошибка подключения: ' + E.Message);
  end;
end;

end.
